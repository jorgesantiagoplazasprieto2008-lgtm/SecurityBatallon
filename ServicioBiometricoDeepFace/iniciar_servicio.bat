@echo off
title Microservicio Biometrico DeepFace - SecurityBatallon
echo ============================================================
echo   MICROSERVICIO DEEPFACE (FASTAPI) - SECURITYBATALLON
echo ============================================================
echo Verificando entorno Python 3.11...
cd /d "%~dp0"
py -3.11 -m uvicorn app.main:app --host 127.0.0.1 --port 8000 --reload
pause
