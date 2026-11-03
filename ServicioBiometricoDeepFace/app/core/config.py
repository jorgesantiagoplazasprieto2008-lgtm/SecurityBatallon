from pathlib import Path
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    APP_NAME: str = "SecurityBatallon - Biometric DeepFace Service"
    APP_VERSION: str = "2.0.0"
    DEBUG: bool = False
    PORT: int = 8000
    HOST: str = "127.0.0.1"

    # Ruta absoluta a la base de fotos enroladas de SecurityBatallon
    # Permite compartir la misma carpeta sin duplicar archivos
    DB_PATH: Path = Path(r"C:\Users\Juan\batallon\SecurityBatallon\ProyectoIndividual\CapturasFaciales").resolve()

    # Modelos soportados: "ArcFace", "Facenet512", "VGG-Face", "GhostFaceNet"
    MODEL_NAME: str = "ArcFace"

    # Detectores: "opencv" (ultra rápido en CPU), "retinaface" (alta precisión), "yolov8"
    DETECTOR_BACKEND: str = "opencv"

    # Métrica de distancia: "cosine", "euclidean", "euclidean_l2"
    DISTANCE_METRIC: str = "cosine"

    # Umbral de distancia para ArcFace con métrica Cosine (típico <= 0.65)
    DISTANCE_THRESHOLD: float = 0.65

    model_config = SettingsConfigDict(
        env_file=".env",
        env_file_encoding="utf-8",
        case_sensitive=True,
        extra="ignore"
    )


settings = Settings()
