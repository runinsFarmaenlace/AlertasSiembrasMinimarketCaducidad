# =============================================
# Script para configurar permisos de SQL Agent
# en la carpeta de la aplicación
# =============================================
# EJECUTAR COMO ADMINISTRADOR
# =============================================

Write-Host "🔧 Configurando permisos para SQL Server Agent..." -ForegroundColor Cyan
Write-Host ""

# Variables
$folder = "C:\AppCaducarSiembrasConsumo"
$logsFolder = "$folder\Logs"
$account = "NT Service\SQLSERVERAGENT"

# Verificar que existe la carpeta principal
if (-not (Test-Path $folder)) {
    Write-Host "❌ ERROR: No existe la carpeta $folder" -ForegroundColor Red
    Write-Host "   Por favor verifica la ruta del ejecutable." -ForegroundColor Yellow
    Read-Host "Presiona ENTER para salir"
    exit
}

Write-Host "✅ Carpeta encontrada: $folder" -ForegroundColor Green

# Crear carpeta Logs si no existe
if (-not (Test-Path $logsFolder)) {
    New-Item -ItemType Directory -Path $logsFolder -Force | Out-Null
    Write-Host "✅ Carpeta Logs creada: $logsFolder" -ForegroundColor Green
} else {
    Write-Host "✅ Carpeta Logs ya existe: $logsFolder" -ForegroundColor Green
}

# Otorgar permisos de Lectura/Ejecución en carpeta principal
Write-Host ""
Write-Host "🔐 Otorgando permisos de Lectura/Ejecución en carpeta principal..." -ForegroundColor Cyan
icacls $folder /grant "${account}:(OI)(CI)RX" /T
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Permisos RX otorgados a $account" -ForegroundColor Green
} else {
    Write-Host "❌ Error al otorgar permisos RX" -ForegroundColor Red
}

# Otorgar permisos de Modificación en carpeta Logs
Write-Host ""
Write-Host "🔐 Otorgando permisos de Escritura en carpeta Logs..." -ForegroundColor Cyan
icacls $logsFolder /grant "${account}:(OI)(CI)M" /T
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Permisos de Modificación otorgados a $account en Logs" -ForegroundColor Green
} else {
    Write-Host "❌ Error al otorgar permisos de escritura" -ForegroundColor Red
}

# Verificar permisos
Write-Host ""
Write-Host "📋 Verificando permisos aplicados..." -ForegroundColor Cyan
Write-Host ""
Write-Host "Permisos en carpeta principal:" -ForegroundColor Yellow
icacls $folder | Select-String "SQLSERVERAGENT"

Write-Host ""
Write-Host "Permisos en carpeta Logs:" -ForegroundColor Yellow
icacls $logsFolder | Select-String "SQLSERVERAGENT"

Write-Host ""
Write-Host "═══════════════════════════════════════════════════" -ForegroundColor Green
Write-Host "✅ CONFIGURACIÓN COMPLETADA" -ForegroundColor Green
Write-Host "═══════════════════════════════════════════════════" -ForegroundColor Green
Write-Host ""
Write-Host "📋 Próximos pasos:" -ForegroundColor Cyan
Write-Host "   1. Recompila el proyecto en Visual Studio"
Write-Host "   2. Copia el .exe y appsettings.json a $folder"
Write-Host "   3. Ejecuta RECREAR_JOB_CORREGIDO.sql en SQL Server"
Write-Host "   4. Revisa los logs en $logsFolder"
Write-Host ""

Read-Host "Presiona ENTER para salir"
