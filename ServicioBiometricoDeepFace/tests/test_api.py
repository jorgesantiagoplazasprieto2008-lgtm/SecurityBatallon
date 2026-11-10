import asyncio
import io
import tempfile
import time
import unittest
from pathlib import Path
from unittest.mock import Mock, patch

from fastapi import HTTPException
from pydantic import ValidationError
from starlette.datastructures import Headers, UploadFile
from deepface.modules.exceptions import FaceNotDetected

from app.api import routes
from app.core.config import Settings
from app.services.face_service import FaceService


def upload(data: bytes, content_type: str = "image/jpeg") -> UploadFile:
    return UploadFile(
        filename="frame.jpg",
        file=io.BytesIO(data),
        headers=Headers({"content-type": content_type}),
    )


class RecognitionRouteTests(unittest.TestCase):
    def test_rejects_non_image_content_type(self) -> None:
        with self.assertRaises(HTTPException) as raised:
            asyncio.run(routes.recognize(upload(b"data", "application/octet-stream")))

        self.assertEqual(raised.exception.status_code, 415)

    def test_rejects_empty_image(self) -> None:
        with self.assertRaises(HTTPException) as raised:
            asyncio.run(routes.recognize(upload(b"")))

        self.assertEqual(raised.exception.status_code, 400)

    def test_rejects_oversized_image_before_inference(self) -> None:
        with patch.object(routes.settings, "MAX_IMAGE_BYTES", 1024):
            with patch.object(routes.face_service, "recognize_face") as recognize:
                with self.assertRaises(HTTPException) as raised:
                    asyncio.run(routes.recognize(upload(b"x" * 1025)))

        self.assertEqual(raised.exception.status_code, 413)
        recognize.assert_not_called()

    def test_runs_inference_off_the_event_loop(self) -> None:
        expected = (False, None, None, 0.0, "NO_FACE_DETECTED", "No face.")
        def recognize_frame(_):
            time.sleep(0.05)
            return expected

        with patch.object(routes.face_service, "recognize_face", side_effect=recognize_frame) as recognize:
            response = asyncio.run(routes.recognize(upload(b"frame")))

        self.assertEqual(response.detection_status, "NO_FACE_DETECTED")
        recognize.assert_called_once_with(b"frame")

    def test_event_loop_remains_available_during_inference(self) -> None:
        result = (False, None, None, 0.0, "NO_FACE_DETECTED", "No face.")
        def slow_recognize(_):
            time.sleep(0.1)
            return result

        with patch.object(routes.face_service, "recognize_face", side_effect=slow_recognize):
            async def verify_health_can_run():
                inference = asyncio.create_task(routes.recognize(upload(b"frame")))
                await asyncio.sleep(0.01)
                self.assertFalse(inference.done())
                return await inference

            response = asyncio.run(verify_health_can_run())

        self.assertEqual(response.detection_status, "NO_FACE_DETECTED")

    def test_returns_service_unavailable_while_model_loads(self) -> None:
        result = (False, None, None, 0.0, "MODEL_LOADING", "Loading.")
        with patch.object(routes.face_service, "recognize_face", return_value=result):
            with self.assertRaises(HTTPException) as raised:
                asyncio.run(routes.recognize(upload(b"frame")))

        self.assertEqual(raised.exception.status_code, 503)
        self.assertEqual(raised.exception.headers["Retry-After"], "5")


class FaceServiceTests(unittest.TestCase):
    def test_rejects_non_loopback_bind_addresses(self) -> None:
        with self.assertRaises(ValidationError):
            Settings(HOST="0.0.0.0", _env_file=None)

    def test_health_response_does_not_expose_local_data_paths(self) -> None:
        response = routes.health_check().model_dump()

        self.assertNotIn("db_path", response)
        self.assertNotIn("DEEPFACE_HOME", response)

    def test_profile_fallback_requires_a_face_detection(self) -> None:
        import numpy as np

        service = FaceService()
        service._extract_face_crop = lambda image: (image, False)
        fake_deepface = Mock()
        fake_deepface.represent.side_effect = FaceNotDetected("No face.")

        with patch("app.services.face_service._load_deepface", return_value=fake_deepface):
            embedding, detected_by_cascade = service._compute_embedding(
                np.zeros((128, 128, 3), dtype=np.uint8)
            )

        self.assertIsNone(embedding)
        self.assertFalse(detected_by_cascade)
        fake_deepface.represent.assert_called_once()

    def test_reindex_does_not_delete_user_files(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            service = FaceService()
            service.db_path = Path(temporary_directory)
            person_directory = service.db_path / "person-1"
            person_directory.mkdir()
            user_file = service.db_path / "notes.pkl"
            user_file.write_bytes(b"do not delete")
            service._model_ready.set()

            with patch.object(service, "_ensure_index_loaded") as reindex:
                self.assertEqual(service.reload_database(), 1)

            self.assertEqual(user_file.read_bytes(), b"do not delete")
            reindex.assert_called_once_with(force=True)

    def test_image_signature_detects_same_second_size_changes(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            service = FaceService()
            service.db_path = Path(temporary_directory)
            person_directory = service.db_path / "person-1"
            person_directory.mkdir()
            image = person_directory / "sample.jpg"
            image.write_bytes(b"a")
            initial_signature = service._get_db_signature()
            image.write_bytes(b"a larger image")

            self.assertNotEqual(initial_signature, service._get_db_signature())

    def test_index_signature_check_is_throttled(self) -> None:
        service = FaceService()
        service._last_db_signature = "unchanged"
        service._last_signature_check = 9.0

        with patch("app.services.face_service.DEEPFACE_AVAILABLE", True):
            with patch("app.services.face_service.time.monotonic", return_value=10.0):
                with patch.object(service, "_get_db_signature") as get_signature:
                    service._ensure_index_loaded()

        get_signature.assert_not_called()

    def test_index_signature_check_resumes_after_interval(self) -> None:
        service = FaceService()
        service._last_db_signature = "unchanged"
        service._last_signature_check = 9.0

        with patch("app.services.face_service.DEEPFACE_AVAILABLE", True):
            with patch("app.services.face_service.time.monotonic", return_value=11.1):
                with patch.object(service, "_get_db_signature", return_value="unchanged") as get_signature:
                    service._ensure_index_loaded()

        get_signature.assert_called_once_with()


if __name__ == "__main__":
    unittest.main()
