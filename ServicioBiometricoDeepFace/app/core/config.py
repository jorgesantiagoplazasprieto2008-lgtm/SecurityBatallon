import ipaddress
from pathlib import Path
from typing import ClassVar

from pydantic import Field, field_validator
from pydantic_settings import BaseSettings, SettingsConfigDict


SERVICE_ROOT = Path(__file__).resolve().parents[2]
PROJECT_ROOT = SERVICE_ROOT.parent / "ProyectoIndividual"


class Settings(BaseSettings):
    SUPPORTED_MODELS: ClassVar[set[str]] = {"ArcFace", "Facenet512", "VGG-Face", "GhostFaceNet"}
    SUPPORTED_DETECTORS: ClassVar[set[str]] = {"opencv", "retinaface", "yolov8", "centerface", "mediapipe"}

    APP_NAME: str = "SecurityBatallon - Biometric DeepFace Service"
    APP_VERSION: str = "2.0.0"
    DEBUG: bool = False
    PORT: int = 8000
    HOST: str = "127.0.0.1"
    DB_PATH: Path = Field(default_factory=lambda: PROJECT_ROOT / "CapturasFaciales")
    DEEPFACE_HOME: Path = Field(default_factory=lambda: Path.home() / ".deepface")
    HAAR_CASCADE_PATH: Path = Field(default_factory=lambda: PROJECT_ROOT / "haarcascade_frontalface_default.xml")
    MAX_IMAGE_BYTES: int = 10 * 1024 * 1024

    # Modelos soportados: "ArcFace", "Facenet512", "VGG-Face", "GhostFaceNet"
    MODEL_NAME: str = "ArcFace"

    # Detectores: "opencv" (ultra rápido en CPU), "retinaface" (alta precisión), "yolov8"
    DETECTOR_BACKEND: str = "opencv"

    # Métrica de distancia: "cosine", "euclidean", "euclidean_l2"
    DISTANCE_METRIC: str = "cosine"

    # Umbral de distancia para ArcFace con métrica Cosine (típico <= 0.65)
    DISTANCE_THRESHOLD: float = 0.65

    @field_validator("DB_PATH", "DEEPFACE_HOME", "HAAR_CASCADE_PATH")
    @classmethod
    def resolve_path(cls, value: Path) -> Path:
        return value.expanduser().resolve()

    @field_validator("PORT")
    @classmethod
    def validate_port(cls, value: int) -> int:
        if not 1 <= value <= 65535:
            raise ValueError("PORT debe estar entre 1 y 65535.")
        return value

    @field_validator("HOST")
    @classmethod
    def validate_host(cls, value: str) -> str:
        if value == "localhost":
            return "127.0.0.1"
        try:
            address = ipaddress.ip_address(value)
        except ValueError as ex:
            raise ValueError("HOST debe ser una dirección IP de loopback.") from ex
        if not address.is_loopback:
            raise ValueError("HOST debe permanecer en loopback para proteger la API biométrica.")
        return value

    @field_validator("MAX_IMAGE_BYTES")
    @classmethod
    def validate_max_image_bytes(cls, value: int) -> int:
        if not 1024 <= value <= 25 * 1024 * 1024:
            raise ValueError("MAX_IMAGE_BYTES debe estar entre 1 KB y 25 MB.")
        return value

    @field_validator("MODEL_NAME")
    @classmethod
    def validate_model(cls, value: str) -> str:
        if value not in cls.SUPPORTED_MODELS:
            raise ValueError(f"Modelo no soportado: {value}.")
        return value

    @field_validator("DETECTOR_BACKEND")
    @classmethod
    def validate_detector(cls, value: str) -> str:
        if value not in cls.SUPPORTED_DETECTORS:
            raise ValueError(f"Detector no soportado: {value}.")
        return value

    @field_validator("DISTANCE_THRESHOLD")
    @classmethod
    def validate_distance_threshold(cls, value: float) -> float:
        if not 0.0 < value <= 2.0:
            raise ValueError("DISTANCE_THRESHOLD debe estar entre 0 y 2.")
        return value

    @field_validator("DISTANCE_METRIC")
    @classmethod
    def validate_distance_metric(cls, value: str) -> str:
        if value != "cosine":
            raise ValueError("El motor ArcFace solo implementa la métrica cosine.")
        return value

    model_config = SettingsConfigDict(
        env_file=str(SERVICE_ROOT / ".env"),
        env_file_encoding="utf-8",
        case_sensitive=True,
        extra="ignore"
    )


settings = Settings()
