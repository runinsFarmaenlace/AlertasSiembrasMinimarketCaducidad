# =============================================
# Script para compilar y desplegar al servidor
# EJECUTAR DESDE LA TERMINAL DE VISUAL STUDIO
# =============================================

param(
    [string]$ServidorDestino = "\\NOMBRE_SERVIDOR\C$\AppCaducarSiembrasConsumo",  # Ajustar nombre del servidor
    [string]$CarpetaLocal = ".\AppAlertasSiembrasPorCaducarMinimarket"
)

Write-Host "🔨 Compilando proyecto..." -ForegroundColor Cyan

# Compilar en modo Release
dotnet build "$CarpetaLocal\AppAlertasSiembrasPorCaducarMinimarket.csproj" --configuration Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error al compilar el proyecto" -ForegroundColor Red
    exit 1
}

Write-Host "✅ Compilación exitosa" -ForegroundColor Green
Write-Host ""

# Ruta del build
$buildPath = "$CarpetaLocal\bin\Release\net8.0"

if (-not (Test-Path $buildPath)) {
    Write-Host "❌ No se encuentra la carpeta de build: $buildPath" -ForegroundColor Red
    exit 1
}

Write-Host "📦 Archivos compilados en: $buildPath" -ForegroundColor Yellow
Get-ChildItem $buildPath -File | Select-Object Name, Length, LastWriteTime | Format-Table
Write-Host ""

# Si no se especificó servidor, copiar localmente para pruebas
if ($ServidorDestino -like "*NOMBRE_SERVIDOR*") {
    Write-Host "⚠️  SERVIDOR NO CONFIGURADO" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Para desplegar automáticamente al servidor, ejecuta:" -ForegroundColor Cyan
    Write-Host '.\Desplegar_A_Servidor.ps1 -ServidorDestino "\\TU_SERVIDOR\C$\AppCaducarSiembrasConsumo"' -ForegroundColor White
    Write-Host ""
    Write-Host "📋 Archivos a copiar manualmente:" -ForegroundColor Yellow
    Write-Host "   DESDE: $buildPath" -ForegroundColor White
    Write-Host "   HACIA: C:\AppCaducarSiembrasConsumo\" -ForegroundColor White
    Write-Host ""
    Write-Host "   Archivos críticos:" -ForegroundColor Yellow
    Write-Host "   - AppAlertasSiembrasPorCaducarMinimarket.exe" -ForegroundColor White
    Write-Host "   - AppAlertasSiembrasPorCaducarMinimarket.dll" -ForegroundColor White
    Write-Host "   - appsettings.json" -ForegroundColor White
    Write-Host "   - EPPlus.dll" -ForegroundColor White
    Write-Host "   - System.Data.SqlClient.dll" -ForegroundColor White
    Write-Host "   - Microsoft.Extensions.*.dll" -ForegroundColor White
    Write-Host "   - Carpeta runtimes\ (si existe)" -ForegroundColor White
    
    Read-Host "`nPresiona ENTER para salir"
    exit
}

# Copiar al servidor
Write-Host "📤 Copiando archivos al servidor: $ServidorDestino" -ForegroundColor Cyan

try {
    # Crear carpeta si no existe
    if (-not (Test-Path $ServidorDestino)) {
        New-Item -ItemType Directory -Path $ServidorDestino -Force | Out-Null
        Write-Host "✅ Carpeta creada en servidor" -ForegroundColor Green
    }

    # Copiar todos los archivos
    Copy-Item -Path "$buildPath\*" -Destination $ServidorDestino -Recurse -Force
    
    Write-Host "✅ Archivos copiados exitosamente" -ForegroundColor Green
    Write-Host ""
    Write-Host "📋 Archivos desplegados en el servidor:" -ForegroundColor Yellow
    Get-ChildItem $ServidorDestino -File | Select-Object Name | Format-Table
    
    Write-Host ""
    Write-Host "═══════════════════════════════════════════════════" -ForegroundColor Green
    Write-Host "✅ DESPLIEGUE COMPLETADO" -ForegroundColor Green
    Write-Host "═══════════════════════════════════════════════════" -ForegroundColor Green
    Write-Host ""
    Write-Host "📋 Próximos pasos:" -ForegroundColor Cyan
    Write-Host "   1. Ejecuta Configurar_Permisos_SQLAgent.ps1 en el servidor"
    Write-Host "   2. Ejecuta RECREAR_JOB_CORREGIDO.sql en SQL Server"
    Write-Host "   3. Ejecuta el Job y revisa los logs"
    
} catch {
    Write-Host "❌ Error al copiar archivos: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "⚠️  Copia los archivos manualmente desde:" -ForegroundColor Yellow
    Write-Host "   $buildPath" -ForegroundColor White
    Write-Host "   HACIA: C:\AppCaducarSiembrasConsumo\" -ForegroundColor White
}

Write-Host ""
Read-Host "Presiona ENTER para salir"
