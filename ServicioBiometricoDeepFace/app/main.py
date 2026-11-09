import sys
import logging
import threading
from contextlib import asynccontextmanager

if sys.platform == "win32":
    try:
        if hasattr(sys.stdout, "reconfigure"):
            sys.stdout.reconfigure(encoding="utf-8", errors="replace")
        if hasattr(sys.stderr, "reconfigure"):
            sys.stderr.reconfigure(encoding="utf-8", errors="replace")
    except Exception:
        pass

from fastapi import FastAPI

from app.core.config import settings
from app.services.face_service import face_service
from app.api.routes import router

logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s [%(levelname)s] %(name)s: %(message)s"
)
logger = logging.getLogger("DeepFaceService")


@asynccontextmanager
async def lifespan(app: FastAPI):
    logger.info("============================================================")
    logger.info("   INICIANDO MICROSERVICIO BIOMÉTRICO DEEPFACE - BATALLÓN   ")
    logger.info(f"   Modelo: {settings.MODEL_NAME} | Detector: {settings.DETECTOR_BACKEND}")
    logger.info(f"   Base de Fotos: {settings.DB_PATH}")
    logger.info("============================================================")
    # Ejecutar warm_up en background para no bloquear el inicio del servidor HTTP
    warmup_thread = threading.Thread(
        target=face_service.warm_up,
        name="deepface-model-warmup",
        daemon=True,
    )
    warmup_thread.start()
    yield
    logger.info("Deteniendo Microservicio Biométrico DeepFace.")


app = FastAPI(
    title=settings.APP_NAME,
    version=settings.APP_VERSION,
    lifespan=lifespan,
    openapi_url="/openapi.json" if settings.DEBUG else None,
    docs_url="/docs" if settings.DEBUG else None,
    redoc_url="/redoc" if settings.DEBUG else None
)

app.include_router(router)

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("app.main:app", host=settings.HOST, port=settings.PORT, reload=settings.DEBUG)
