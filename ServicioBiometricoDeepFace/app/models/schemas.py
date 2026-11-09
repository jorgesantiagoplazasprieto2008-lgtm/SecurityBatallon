from typing import Optional
from pydantic import BaseModel, Field


class RecognitionResponse(BaseModel):
    match: bool = Field(..., description="True si el rostro coincide con alguien enrolado")
    identity: Optional[str] = Field(None, description="Número de cédula militar/civil detectado")
    distance: Optional[float] = Field(None, description="Distancia métrica (ej. Cosine Distance)")
    threshold: Optional[float] = Field(None, description="Umbral máximo militar de aceptación")
    confidence: float = Field(0.0, description="Nivel de confianza normalizado entre 0.0 y 1.0")
    detection_status: str = Field(
        ...,
        description="SUCCESS, NO_MATCH, NO_FACE_DETECTED, MODEL_LOADING, DEEPFACE_NOT_INSTALLED, ERROR",
    )
    message: str = Field(..., description="Mensaje pericial explicativo")
    execution_time_ms: float = Field(..., description="Tiempo de inferencia en milisegundos")


class SyncResponse(BaseModel):
    success: bool
    message: str
    enrolled_count: int


class HealthResponse(BaseModel):
    status: str
    engine: str
    model: str
    detector: str
    database_ready: bool
    total_subjects: int
    model_ready: bool
    model_error: Optional[str] = None
