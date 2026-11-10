import os
import logging
import threading
import importlib
import importlib.util
import time
from pathlib import Path
from typing import Any, Tuple, Optional, Dict, List

import cv2
import numpy as np

from app.core.config import settings

logger = logging.getLogger(__name__)
DB_SIGNATURE_CHECK_INTERVAL_SECONDS = 2.0

DeepFace: Any = None
try:
    DEEPFACE_AVAILABLE = importlib.util.find_spec("deepface") is not None
except (ImportError, ValueError):
    DEEPFACE_AVAILABLE = False


def _load_deepface() -> Any:
    global DeepFace, DEEPFACE_AVAILABLE
    if not DEEPFACE_AVAILABLE:
        raise RuntimeError("DeepFace no está instalado actualmente en el entorno Python.")
    if DeepFace is None:
        try:
            settings.DEEPFACE_HOME.mkdir(parents=True, exist_ok=True)
            os.environ["DEEPFACE_HOME"] = str(settings.DEEPFACE_HOME)
            DeepFace = importlib.import_module("deepface.DeepFace")
        except Exception:
            DEEPFACE_AVAILABLE = False
            logger.exception("No se pudo cargar DeepFace y sus dependencias.")
            raise
    return DeepFace


class FaceService:
    def __init__(self):
        self.model_name = settings.MODEL_NAME
        self.detector_backend = settings.DETECTOR_BACKEND
        self.distance_metric = settings.DISTANCE_METRIC
        self.threshold = settings.DISTANCE_THRESHOLD
        self.db_path = settings.DB_PATH

        # Ruta al clasificador Haar Cascade del proyecto (compatible con OpenCV 5.x)
        cascade_candidates = [
            settings.HAAR_CASCADE_PATH,
            self.db_path.parent / "haarcascade_frontalface_default.xml",
            self.db_path.parent / "bin" / "haarcascade_frontalface_default.xml",
            Path(cv2.data.haarcascades) / "haarcascade_frontalface_default.xml",
        ]
        self.cascade_path: Optional[Path] = next((p for p in cascade_candidates if p.exists()), None)
        self._cascade: Optional[cv2.CascadeClassifier] = (
            cv2.CascadeClassifier(str(self.cascade_path)) if self.cascade_path else None
        )

        # Caché en memoria de embeddings ArcFace por persona: {cedula: [(filename, norm_vec), ...]}
        self._embeddings_cache: Dict[str, List[Tuple[str, np.ndarray]]] = {}
        self._last_db_signature: Optional[str] = None
        self._last_signature_check = 0.0
        self._cascade_lock = threading.Lock()
        self._index_lock = threading.Lock()
        self._inference_lock = threading.Lock()
        self._model_ready = threading.Event()
        self._model_error: Optional[str] = None

    def _enhance_backlight(self, img_bgr: np.ndarray) -> np.ndarray:
        """
        Compensa contraluz fuerte (ventanas detrás del rostro) y sombras asimétricas
        mediante CLAHE en el canal de luminancia (LAB) + corrección Gamma adaptativa.
        """
        lab = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2LAB)
        l, a, b = cv2.split(lab)
        clahe = cv2.createCLAHE(clipLimit=3.5, tileGridSize=(8, 8))
        cl = clahe.apply(l)
        if float(np.mean(cl)) < 145.0:
            lut = np.array([((i / 255.0) ** 0.60) * 255 for i in range(256)], dtype="uint8")
            cl = cv2.LUT(cl, lut)
        return cv2.cvtColor(cv2.merge((cl, a, b)), cv2.COLOR_LAB2BGR)

    def _extract_face_crop(self, img_bgr: np.ndarray) -> Tuple[np.ndarray, bool]:
        """
        Extrae el recorte facial compensando contraluz.
        Si el rostro está en perfil o inclinado y el detector frontal no dispara,
        utiliza la región anatómica central superior de la cámara para permitir que ArcFace
        extraiga el embedding sin fallar.
        """
        enh = self._enhance_backlight(img_bgr)
        h_img, w_img = enh.shape[:2]

        if self._cascade is not None and not self._cascade.empty():
            min_dim = max(80, int(min(h_img, w_img) * 0.17))
            gray = cv2.cvtColor(enh, cv2.COLOR_BGR2GRAY)
            gray_eq = cv2.equalizeHist(gray)

            for g in (gray, gray_eq):
                for sf, mn in ((1.10, 4), (1.08, 3), (1.05, 2)):
                    with self._cascade_lock:
                        faces = self._cascade.detectMultiScale(g, sf, mn, minSize=(min_dim, min_dim))
                    if faces is not None and len(faces) > 0:
                        # Filtrar falsos positivos en la zona inferior (pecho/camisa)
                        valid = [f for f in faces if (f[1] + f[3] * 0.5) < h_img * 0.74]
                        if valid:
                            x, y, w, h = sorted(valid, key=lambda f: f[2] * f[3], reverse=True)[0]
                            pad = int(0.12 * w)
                            x0, y0 = max(0, x - pad), max(0, y - pad)
                            x1, y1 = min(w_img, x + w + pad), min(h_img, y + h + pad)
                            return enh[y0:y1, x0:x1], True

        # Fallback para capturas en perfil o contraluz extremo: zona anatómica central de cabeza
        cx0, cy0 = int(w_img * 0.22), int(h_img * 0.06)
        cx1, cy1 = int(w_img * 0.78), int(h_img * 0.74)
        return enh[cy0:cy1, cx0:cx1], False

    def _compute_embedding(self, img_bgr: np.ndarray) -> Tuple[Optional[np.ndarray], bool]:
        crop, found_cascade = self._extract_face_crop(img_bgr)
        deepface = _load_deepface()
        with self._inference_lock:
            if found_cascade:
                rep = deepface.represent(
                    img_path=crop,
                    model_name=self.model_name,
                    detector_backend="skip",
                    enforce_detection=False,
                )
            else:
                from deepface.modules.exceptions import FaceNotDetected

                try:
                    rep = deepface.represent(
                        img_path=crop,
                        model_name=self.model_name,
                        detector_backend=self.detector_backend,
                        enforce_detection=True,
                    )
                except FaceNotDetected:
                    return None, False

        if not rep:
            return None, found_cascade
        vec = np.array(rep[0]["embedding"], dtype=np.float32)
        norm = float(np.linalg.norm(vec))
        if norm <= 1e-9:
            return None, found_cascade
        return vec / norm, found_cascade

    def _get_db_signature(self) -> str:
        if not self.db_path.exists():
            return ""
        files = sorted(self.db_path.glob("**/*.jpg")) + sorted(self.db_path.glob("**/*.png"))
        parts = [
            f"{p.relative_to(self.db_path)}:{p.stat().st_mtime_ns}:{p.stat().st_size}"
            for p in files
            if p.parent != self.db_path
        ]
        return "|".join(parts)

    def _ensure_index_loaded(self, force: bool = False) -> None:
        if not DEEPFACE_AVAILABLE:
            return
        with self._index_lock:
            now = time.monotonic()
            if (
                not force
                and self._last_db_signature is not None
                and now - self._last_signature_check < DB_SIGNATURE_CHECK_INTERVAL_SECONDS
            ):
                return

            sig = self._get_db_signature()
            if not force and sig == self._last_db_signature:
                self._last_signature_check = now
                return

            new_cache: Dict[str, List[Tuple[str, np.ndarray]]] = {}
            if self.db_path.exists():
                for person_dir in sorted(d for d in self.db_path.iterdir() if d.is_dir()):
                    cedula = person_dir.name
                    photos = sorted(person_dir.glob("*.jpg")) + sorted(person_dir.glob("*.png"))
                    for photo_path in photos:
                        try:
                            img = cv2.imread(str(photo_path))
                            if img is None or img.size == 0:
                                continue
                            emb, _ = self._compute_embedding(img)
                            if emb is not None:
                                new_cache.setdefault(cedula, []).append((photo_path.name, emb))
                        except Exception as ex:
                            logger.warning(f"No se pudo indexar {photo_path}: {ex}")

            self._embeddings_cache = new_cache
            self._last_db_signature = sig
            self._last_signature_check = time.monotonic()
            total_embs = sum(len(v) for v in self._embeddings_cache.values())
            logger.info(
                f"✅ Índice vectorial ArcFace actualizado: {len(self._embeddings_cache)} personas, {total_embs} muestras."
            )

    def warm_up(self) -> None:
        """
        Precarga el modelo de Deep Learning y construye el índice de embeddings en memoria.
        """
        if not DEEPFACE_AVAILABLE:
            self._model_error = "DeepFace no está instalado en el entorno Python."
            logger.info("ℹ️ DeepFace no disponible. El servicio responderá en modo diagnóstico/fallback.")
            return

        logger.info(f"⏳ Precargando modelo DeepFace '{self.model_name}' con compensación de contraluz...")
        try:
            _load_deepface().build_model(model_name=self.model_name)
            self._ensure_index_loaded(force=True)
            self._model_error = None
            self._model_ready.set()
            logger.info("✅ Modelo de Deep Learning e índice biométrico cargados exitosamente en memoria.")
        except Exception:
            self._model_error = f"No se pudo cargar el modelo {self.model_name}."
            logger.exception("No se pudo precargar el modelo DeepFace.")

    def reload_database(self) -> int:
        """
        Reconstruye el índice vectorial en memoria sin modificar las fotos enroladas.
        """
        if not self.model_ready:
            raise RuntimeError("El modelo biométrico aún no está listo.")

        if not self.db_path.exists():
            self.db_path.mkdir(parents=True, exist_ok=True)

        self._ensure_index_loaded(force=True)
        carpetas = [d for d in self.db_path.iterdir() if d.is_dir()]
        total_fotos = len(list(self.db_path.glob("**/*.jpg"))) + len(list(self.db_path.glob("**/*.png")))
        logger.info(f"🔄 Base biométrica sincronizada: {len(carpetas)} carpetas de personal, {total_fotos} fotos.")
        return len(carpetas)

    def extract_identity(self, file_path_str: str) -> str:
        p = Path(file_path_str)
        if p.parent != self.db_path:
            return p.parent.name
        return p.stem.split("_")[0]

    def count_enrolled(self) -> int:
        if not self.db_path.exists():
            return 0
        return len([d for d in self.db_path.iterdir() if d.is_dir()])

    @property
    def deepface_available(self) -> bool:
        return DEEPFACE_AVAILABLE

    @property
    def model_ready(self) -> bool:
        return self._model_ready.is_set()

    @property
    def model_error(self) -> Optional[str]:
        return self._model_error

    @property
    def indexed_subjects(self) -> int:
        return len(self._embeddings_cache)

    def recognize_face(self, image_bytes: bytes) -> Tuple[bool, Optional[str], Optional[float], float, str, str]:
        """
        Ejecuta la inferencia de reconocimiento facial usando embeddings ArcFace normalizados
        con compensación automática de contraluz (CLAHE + Gamma).
        Retorna: (match, identity, distance, confidence, status, message)
        """
        if not DEEPFACE_AVAILABLE:
            return False, None, None, 0.0, "DEEPFACE_NOT_INSTALLED", (
                "La librería DeepFace no está instalada en el entorno Python. "
                "Ejecute: py -3.11 -m pip install deepface"
            )

        if not self.model_ready:
            return False, None, None, 0.0, "MODEL_LOADING", (
                "El modelo biométrico todavía se está preparando. Intente nuevamente en unos momentos."
            )

        if not self.db_path.exists() or not any(self.db_path.iterdir()):
            return False, None, None, 0.0, "NO_ENROLLED_FACES", "La base de datos de fotos biométricas está vacía."

        try:
            self._ensure_index_loaded(force=False)
            if not self._embeddings_cache:
                return False, None, None, 0.0, "NO_ENROLLED_FACES", "No hay muestras válidas indexadas."

            nparr = np.frombuffer(image_bytes, np.uint8)
            img_bgr = cv2.imdecode(nparr, cv2.IMREAD_COLOR)
            if img_bgr is None or img_bgr.size == 0:
                return False, None, None, 0.0, "ERROR", "No se pudo decodificar el fotograma recibido."

            query_emb, found_cascade = self._compute_embedding(img_bgr)
            if query_emb is None:
                return False, None, None, 0.0, "NO_FACE_DETECTED", "No se detectó ningún rostro en el sensor."

            best_identity: Optional[str] = None
            best_distance: float = 999.0

            for cedula, samples in self._embeddings_cache.items():
                for _, sample_emb in samples:
                    dist = 1.0 - float(np.dot(query_emb, sample_emb))
                    if dist < best_distance:
                        best_distance = dist
                        best_identity = cedula

            # Si no se detectó por cascada frontal (rostro en perfil o contraluz severo),
            # exigir umbral ligeramente más estricto para evitar falsos positivos con fondo vacío
            effective_threshold = self.threshold if found_cascade else min(self.threshold, 0.55)

            if best_identity is not None and best_distance <= effective_threshold:
                conf = max(0.65, min(0.99, 1.0 - (best_distance / self.threshold) * 0.34))
                logger.info(
                    f"✅ Rostro reconocido: C.C. {best_identity} | CosineDist={best_distance:.4f} | Conf={conf*100:.1f}% | Cascade={found_cascade}"
                )
                return True, best_identity, best_distance, conf, "SUCCESS", f"Identidad militar validada: C.C. {best_identity}."
            else:
                logger.info(
                    f"❌ Sin coincidencia: Mejor candidato={best_identity} | CosineDist={best_distance:.4f} (Umbral={effective_threshold:.2f})"
                )
                return False, None, best_distance, 0.0, "NO_MATCH", (
                    f"Distancia ({best_distance:.3f}) excede el umbral militar ({effective_threshold:.3f})."
                )

        except Exception as ex:
            logger.error(f"Error en inferencia DeepFace: {ex}", exc_info=True)
            return False, None, None, 0.0, "ERROR", "No se pudo completar la inferencia biométrica."


face_service = FaceService()
