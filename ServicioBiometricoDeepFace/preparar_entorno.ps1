$ErrorActionPreference = "Stop"

$serviceRoot = $PSScriptRoot
$environmentPath = Join-Path $serviceRoot ".venv"
$pythonPath = Join-Path $environmentPath "Scripts\python.exe"
$requirementsPath = Join-Path $serviceRoot "requirements.txt"

$pythonLauncher = Get-Command py -ErrorAction SilentlyContinue
if (-not $pythonLauncher) {
    throw "Instala CPython 3.11 x64 antes de preparar el servicio."
}

$pythonVersion = & $pythonLauncher.Source -3.11 --version 2>&1
if ($LASTEXITCODE -ne 0 -or $pythonVersion -notmatch "Python 3\.11\.") {
    throw "Se requiere CPython 3.11; versión encontrada: $pythonVersion"
}

$pythonBits = & $pythonLauncher.Source -3.11 -c "import struct; print(struct.calcsize('P') * 8)"
if ($LASTEXITCODE -ne 0 -or $pythonBits.Trim() -ne "64") {
    throw "El servicio requiere CPython 3.11 de 64 bits."
}

if (-not (Test-Path $pythonPath)) {
    & $pythonLauncher.Source -3.11 -m venv $environmentPath
    if ($LASTEXITCODE -ne 0) {
        throw "No se pudo crear el entorno virtual del servicio."
    }
}

& $pythonPath -m pip install --disable-pip-version-check --requirement $requirementsPath
if ($LASTEXITCODE -ne 0) {
    throw "No se pudieron instalar las dependencias biométricas fijadas."
}

& $pythonPath -m pip check
if ($LASTEXITCODE -ne 0) {
    throw "El entorno Python tiene dependencias incompatibles."
}

Push-Location $serviceRoot
try {
    & $pythonPath -m unittest discover -s tests -v
    if ($LASTEXITCODE -ne 0) {
        throw "Fallaron las pruebas del microservicio."
    }

    & $pythonPath -c "from app.main import app; from app.core.config import settings; print(f'API validada: {settings.APP_NAME} en {settings.HOST}:{settings.PORT}')"
    if ($LASTEXITCODE -ne 0) {
        throw "No se pudo importar la aplicación FastAPI."
    }
} finally {
    Pop-Location
}

Write-Host "Entorno listo. Copia .env.example a .env y configura las rutas de datos persistentes."
Write-Host "La primera carga de ArcFace requiere acceso a Internet para descargar sus pesos."
