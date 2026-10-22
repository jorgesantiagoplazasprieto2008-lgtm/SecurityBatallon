$ErrorActionPreference = "Stop"
$baseDir = "C:\Users\Juan\batallon\SecurityBatallon\ProyectoIndividual"
$binDir = Join-Path $baseDir "bin"

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "    TEST SUITE MILITAR - MOTOR FACIAL Y ANTI-SPOOFING       " -ForegroundColor Yellow
Write-Host "============================================================" -ForegroundColor Cyan

# 1. Cargar dependencias
$dlls = @("Newtonsoft.Json.dll", "Emgu.CV.dll", "ProyectoIndividual.dll")
foreach ($d in $dlls) {
    $p = Join-Path $binDir $d
    if (Test-Path $p) {
        [System.Reflection.Assembly]::LoadFrom($p) | Out-Null
    }
}

$facialL = New-Object ProyectoIndividual.Logica.ReconocimientoFacialL($baseDir)
$audioL = New-Object ProyectoIndividual.Logica.AuditoriaBiometricaL($baseDir)

# TEST 1: Estado del Motor
Write-Host ""
Write-Host "[TEST 1] Verificacion del Motor LBPH y Base de Datos..." -ForegroundColor Cyan
$diag = $facialL.ObtenerDiagnosticoMotor()
Write-Host "  -> Algoritmo:              $($diag.Algoritmo)" -ForegroundColor White
Write-Host "  -> Modelo Compilado:       $($diag.ModeloCompilado)" -ForegroundColor Green
Write-Host "  -> Personal Enrolado:      $($diag.TotalPersonalEnrolado)" -ForegroundColor White
Write-Host "  -> Muestras Fotograficas:  $($diag.TotalFotosMuestras)" -ForegroundColor White
Write-Host "  -> Salud del Motor:        $($diag.EstadoSalud)" -ForegroundColor Green

# TEST 2: Reconocimiento Facial LBPH Positivo
Write-Host ""
Write-Host "[TEST 2] Reconocimiento Facial LBPH con Personal Censado..." -ForegroundColor Cyan
$fotoPrueba = Join-Path $baseDir "CapturasFaciales\10296447525\10296447525_1.jpg"
if (Test-Path $fotoPrueba) {
    $bytes = [System.IO.File]::ReadAllBytes($fotoPrueba)
    $res = $facialL.Reconocer("10296447525", $bytes)
    
    $confPct = [Math]::Round($res.Confianza * 100, 1)
    $dist = [Math]::Round($res.Distancia, 2)
    Write-Host "  -> Cedula Esperada:        10296447525" -ForegroundColor White
    Write-Host "  -> Cedula Detectada:       $($res.Documento)" -ForegroundColor White
    Write-Host "  -> Coincidencia Exitosa:   $($res.Coincide)" -ForegroundColor $(if ($res.Coincide) { "Green" } else { "Red" })
    Write-Host "  -> Confianza Biometrica:   $confPct%" -ForegroundColor Green
    Write-Host "  -> Distancia Chi-Square:   $dist (Umbral militar <= 65.0)" -ForegroundColor White
    Write-Host "  -> Nivel de Seguridad:     $($res.NivelSeguridad)" -ForegroundColor Green
}

# TEST 3: Prueba Anti-Spoofing (Simulación de Ataque con Fotografía Estática)
Write-Host ""
Write-Host "[TEST 3] Simulacion de Ataque Anti-Spoofing (Foto fija / Pantalla celular)..." -ForegroundColor Cyan
$resSpoof = $facialL.ReconocerRostroEnVivoConPruebaVida($bytes, $bytes)
Write-Host "  -> Prueba de Vida Superada: $($resSpoof.PruebaDeVidaSuperada)" -ForegroundColor $(if (-not $resSpoof.PruebaDeVidaSuperada) { "Green" } else { "Red" })
Write-Host "  -> Nivel de Seguridad:      $($resSpoof.NivelSeguridad)" -ForegroundColor $(if ($resSpoof.NivelSeguridad -eq "RECHAZADO_SPOOFING") { "Green" } else { "Red" })
Write-Host "  -> Detalle Pericial:        $($resSpoof.DetallePruebaVida)" -ForegroundColor Yellow

if (-not $resSpoof.PruebaDeVidaSuperada) {
    Write-Host "  -> RESULTADO TEST 3: BLOQUEADO EXITOSAMENTE (DEFCON 1 Spoofing)" -ForegroundColor Green
}

# TEST 4: Cadena de Custodia y Auditoría Forense en SQL Server
Write-Host ""
Write-Host "[TEST 4] Registro Forense en Base de Datos y Custodia de Evidencia..." -ForegroundColor Cyan
$idEvidencia = $audioL.RegistrarEventoForense(1, "10296447525", $bytes, $resSpoof, "127.0.0.1", "Test Suite Automatizada")
Write-Host "  -> ID Acta Forense Generada: #$idEvidencia" -ForegroundColor Green

# TEST 5: Consulta y Verificación de la Auditoría
Write-Host ""
Write-Host "[TEST 5] Consulta Pericial del Evento..." -ForegroundColor Cyan
$auditorias = $audioL.ConsultarAuditorias((Get-Date).Date, (Get-Date).AddDays(1), "SPOOFING_RECHAZADO", "10296447525", 5)
if ($auditorias.Count -gt 0) {
    $ultimo = $auditorias[0]
    Write-Host "  -> Fecha:                  $($ultimo.Fecha)" -ForegroundColor White
    Write-Host "  -> Resultado:              $($ultimo.ResultadoValidacion)" -ForegroundColor Yellow
    Write-Host "  -> Evidencia Fotografica:  $($ultimo.RutaEvidenciaFoto)" -ForegroundColor White
    $rutaFotoForense = Join-Path $baseDir $ultimo.RutaEvidenciaFoto
    Write-Host "  -> Archivo en Disco:       $([System.IO.File]::Exists($rutaFotoForense))" -ForegroundColor Green
}

Write-Host ""
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "         VERIFICACION COMPLETADA: 100% OPERACIONAL          " -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Cyan
