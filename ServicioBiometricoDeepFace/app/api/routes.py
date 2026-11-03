import time
from fastapi import APIRouter, UploadFile, File, HTTPException, status
from app.models.schemas import RecognitionResponse, SyncResponse, HealthResponse
from app.services.face_service import face_service, DEEPFACE_AVAILABLE
from app.core.config import settings

router = APIRouter(prefix="/api/v1", tags=["Reconocimiento Biométrico"])


@router.post("/recognize", response_model=RecognitionResponse, summary="Reconocer rostro contra la base militar")
async def recognize(file: UploadFile = File(..., description="Fotograma capturado por el sensor (JPEG/PNG)")):
    """
    Recibe el fotograma en formato binario (multipart/form-data), ejecuta la red neuronal DeepFace
    y retorna la identidad militar correspondiente.
    """
    if not file.content_type or not file.content_type.startswith("image/"):
        raise HTTPException(
            status_code=status.HTTP_400_BAD_REQUEST,
            detail="El archivo enviado debe ser una imagen válida (JPEG, PNG)."
        )

    start_time = time.time()
    image_bytes = await file.read()

    if len(image_bytes) == 0:
        raise HTTPException(
            status_code=status.HTTP_400_BAD_REQUEST,
            detail="El fotograma enviado está vacío."
        )

    match, identity, distance, confidence, det_status, message = face_service.recognize_face(image_bytes)
    exec_time = (time.time() - start_time) * 1000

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
def sync_database():
    """
    Invalida los archivos de caché .pkl y reindexa las fotos enroladas.
    Invocado automáticamente por C# tras registrar nuevo personal.
    """
    try:
        count = face_service.reload_database()
        return SyncResponse(
            success=True,
            message=f"Base biométrica sincronizada. {count} identidades militares indexadas.",
            enrolled_count=count
        )
    except Exception as ex:
        raise HTTPException(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail=f"Error en sincronización: {str(ex)}"
        )


@router.get("/health", response_model=HealthResponse, summary="Diagnóstico de salud del servicio")
def health_check():
    """
    Verifica el estado del servicio, modelo configurado y base de fotos.
    """
    count = face_service.count_enrolled()
    return HealthResponse(
        status="ONLINE",
        engine="DeepFace (Deep Learning CNN)" if DEEPFACE_AVAILABLE else "DeepFace (Pendiente dependencias)",
        model=settings.MODEL_NAME,
        detector=settings.DETECTOR_BACKEND,
        db_path=str(settings.DB_PATH),
        database_ready=count > 0,
        total_subjects=count
    )
