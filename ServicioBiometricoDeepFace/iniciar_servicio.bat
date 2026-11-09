@echo off
title Microservicio Biometrico DeepFace - SecurityBatallon
cd /d "%~dp0"
if not exist ".venv\Scripts\python.exe" (
    echo No se encontro el entorno virtual. Ejecuta preparar_entorno.ps1 primero.
    exit /b 1
)
set PYTHONUNBUFFERED=1
".venv\Scripts\python.exe" -m uvicorn app.main:app --host 127.0.0.1 --port 8000 --workers 1
exit /b %ERRORLEVEL%
