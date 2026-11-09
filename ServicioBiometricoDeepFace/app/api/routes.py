import time
import logging
from fastapi import APIRouter, UploadFile, File, HTTPException, status
from starlette.concurrency import run_in_threadpool
from app.models.schemas import RecognitionResponse, SyncResponse, HealthResponse
from app.services.face_service import face_service
from app.core.config import settings

logger = logging.getLogger(__name__)
router = APIRouter(prefix="/api/v1", tags=["Reconocimiento Biométrico"])


@router.post("/recognize", response_model=RecognitionResponse, summary="Reconocer rostro contra la base militar")
async def recognize(file: UploadFile = File(..., description="Fotograma capturado por el sensor (JPEG/PNG)")):
    """
    Recibe el fotograma en formato binario (multipart/form-data), ejecuta la red neuronal DeepFace
    y retorna la identidad militar correspondiente.
    """
    if file.content_type not in {"image/jpeg", "image/png"}:
        raise HTTPException(
            status_code=status.HTTP_415_UNSUPPORTED_MEDIA_TYPE,
            detail="El archivo enviado debe ser una imagen válida (JPEG, PNG)."
        )

    start_time = time.perf_counter()
    image = bytearray()
    while True:
        chunk = await file.read(min(64 * 1024, settings.MAX_IMAGE_BYTES + 1 - len(image)))
        if not chunk:
            break
        image.extend(chunk)
        if len(image) > settings.MAX_IMAGE_BYTES:
            raise HTTPException(
                status_code=status.HTTP_413_CONTENT_TOO_LARGE,
                detail=f"La imagen excede el límite de {settings.MAX_IMAGE_BYTES} bytes.",
            )

    if not image:
        raise HTTPException(
            status_code=status.HTTP_400_BAD_REQUEST,
            detail="El fotograma enviado está vacío."
        )

    try:
        match, identity, distance, confidence, det_status, message = await run_in_threadpool(
            face_service.recognize_face,
            bytes(image),
        )
    except Exception:
        logger.exception("Error inesperado durante el reconocimiento facial.")
        raise HTTPException(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail="No se pudo completar el reconocimiento facial.",
        )

    if det_status == "MODEL_LOADING":
        raise HTTPException(
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
            detail=message,
            headers={"Retry-After": "5"},
        )

    exec_time = (time.perf_counter() - start_time) * 1000

    return RecognitionResponse(
        match=match,
        identity=identity,
        distance=distance,
        threshold=settings.DISTANCE_THRESHOLD,
        confidence=confidence,
        detection_status=det_status,
        message=message,
        execution_time_ms=round(exec_time, 2)
    )


@router.post("/sync", response_model=SyncResponse, summary="Refrescar base de datos biométrica")
async def sync_database():
    """
    Invalida los archivos de caché .pkl y reindexa las fotos enroladas.
    Invocado automáticamente por C# tras registrar nuevo personal.
    """
    try:
        count = await run_in_threadpool(face_service.reload_database)
        return SyncResponse(
            success=True,
            message=f"Base biométrica sincronizada. {count} identidades militares indexadas.",
            enrolled_count=count
        )
    except Exception:
        if not face_service.model_ready:
            raise HTTPException(
                status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
                detail="El modelo biométrico aún no está listo.",
                headers={"Retry-After": "5"},
            )
        logger.exception("Error al sincronizar la base biométrica.")
        raise HTTPException(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail="No se pudo sincronizar la base biométrica.",
        )


@router.get("/health", response_model=HealthResponse, summary="Diagnóstico de salud del servicio")
def health_check():
    """
    Verifica el estado del servicio, modelo configurado y base de fotos.
    """
    count = face_service.count_enrolled()
    ready = face_service.model_ready
    return HealthResponse(
        status="ONLINE" if ready else "DEGRADED" if face_service.model_error else "STARTING",
        engine="DeepFace (Deep Learning CNN)" if face_service.deepface_available else "DeepFace (Pendiente dependencias)",
        model=settings.MODEL_NAME,
        detector=settings.DETECTOR_BACKEND,
        database_ready=face_service.indexed_subjects > 0,
        total_subjects=count,
        model_ready=ready,
        model_error=face_service.model_error
    )
