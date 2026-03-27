# 📅 GUÍA DE IMPLEMENTACIÓN CON TASK SCHEDULER Y EXCEL
# Sistema de Alertas de Siembras - Minimarket Farmaenlace

---

## 🎯 CONFIGURACIÓN ELEGIDA

✅ **Task Scheduler en servidor de aplicaciones**  
✅ **Excel adjunto** (en vez de tabla HTML en el correo)  
✅ **Conexión remota a SQL Server**

---

## 📊 FLUJO DEL SISTEMA

```
[Servidor de Aplicaciones]                    [Servidor SQL Server]
        ↓                                            ↑
Windows Task Scheduler (07:00)                       |
        ↓                                            |
Ejecuta .exe                          ---- ConnectionString ----
        ↓
Consulta SP: sp_ObtenerSiembrasPorCaducar
        ↓
Genera Excel en carpeta temporal
        ↓
Envía correo con Excel adjunto (ADEnvioCorreo)
        ↓
Elimina archivo temporal
```

---

## 📦 PASO 1: INSTALAR STORED PROCEDURE EN SQL SERVER

```sql
-- Conectar a SQL Server Management Studio
-- Ejecutar: Database/sp_ObtenerSiembrasPorCaducar.sql

USE [TU_BASE_DATOS]
GO

-- El SP se crea en esquema abst
-- Verificar:
SELECT * FROM sys.procedures WHERE name = 'sp_ObtenerSiembrasPorCaducar'

-- Otorgar permisos
GRANT EXECUTE ON [abst].[sp_ObtenerSiembrasPorCaducar] TO [usuario_app_minimarket];
```

---

## 🖥️ PASO 2: COPIAR EJECUTABLE AL SERVIDOR DE APLICACIONES

### En tu máquina de desarrollo:

```powershell
# 1. Compilar en Release
cd C:\ProyectosAzure\AppSiembrasMinimarket\AppAlertasSiembrasPorCaducarMinimarket
dotnet publish --configuration Release --runtime win-x64 --self-contained true -o C:\Temp\PublishSiembras

# 2. Copiar al servidor de aplicaciones (ajustar nombre de servidor)
$servidorApp = "APP-SERVER-01"
$rutaDestino = "\\$servidorApp\C$\Apps\Minimarket"

# Crear carpeta si no existe
New-Item -Path $rutaDestino -ItemType Directory -Force

# Copiar todos los archivos
Copy-Item "C:\Temp\PublishSiembras\*" -Destination $rutaDestino -Recurse -Force

Write-Host "✅ Archivos copiados a: $rutaDestino"
```

### Verificar archivos en servidor:

```powershell
# Conectar al servidor (RDP o PowerShell remoto)
dir C:\Apps\Minimarket

# Archivos esperados:
# - AppAlertasSiembrasPorCaducarMinimarket.exe
# - appsettings.json
# - EPPlus.dll
# - System.Data.SqlClient.dll
# - Microsoft.Extensions.*.dll
# - etc.
```

---

## ⚙️ PASO 3: CONFIGURAR appsettings.json EN EL SERVIDOR

Editar `C:\Apps\Minimarket\appsettings.json`:

```json
{
  "ConnectionStrings": {
    "MinimarketConnection": "Server=SQL-SERVER-01;Database=Farmaenlace_Minimarket;User Id=app_minimarket;Password=SecurePass123!;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "EmailSettings": {
    "SmtpServer": "smtp-mail.outlook.com",
    "SmtpPassword": "Yuqu3364",
    "SmtpUser": "abastecimiento@farmaenlace.com",
    "EmailFrom": "abastecimiento@farmaenlace.com",
    "EmailTo": "inventario@farmaenlace.com,minimarket@farmaenlace.com,supervisor@farmaenlace.com"
  },
  "NotificationSettings": {
    "DiasAnticipacion": 7
  }
}
```

### ⚠️ **Valores a ajustar:**

| Campo | Valor de ejemplo | Descripción |
|-------|------------------|-------------|
| `Server` | `SQL-SERVER-01` | Nombre o IP del servidor SQL |
| `Database` | `Farmaenlace_Minimarket` | Nombre de la base de datos |
| `User Id` | `app_minimarket` | Usuario SQL con permisos |
| `Password` | `SecurePass123!` | Contraseña del usuario |
| `EmailTo` | `user1@...,user2@...` | Destinatarios separados por coma |
| `DiasAnticipacion` | `7` | Días de anticipación (ajustable) |

---

## 🧪 PASO 4: PROBAR EJECUCIÓN MANUAL

### En el servidor de aplicaciones:

```powershell
# Abrir PowerShell como Administrador
cd C:\Apps\Minimarket

# Ejecutar manualmente
.\AppAlertasSiembrasPorCaducarMinimarket.exe

# Salida esperada:
# ═══════════════════════════════════════════════════════════
#    Sistema de Alertas de Siembras por Caducar
#    Minimarket Farmaenlace
# ═══════════════════════════════════════════════════════════
# 
# 🚀 Iniciando proceso de notificación de siembras...
# 📅 Fecha de ejecución: 2024-XX-XX 10:30:00
# ⚙️ Días de anticipación: 7
# 📧 Destinatarios: inventario@farmaenlace.com,...
# ⚠️ Se encontraron 25 siembra(s) próxima(s) a caducar.
# 📊 Archivo Excel generado: C:\Users\...\Temp\Siembras_Caducar_20240115_103000.xlsx
# ✅ Correo enviado exitosamente a: ...
# 📎 Archivo adjunto: Siembras_Caducar_20240115_103000.xlsx
# 🗑️ Archivo temporal eliminado
# ✅ Proceso completado exitosamente. 25 registros notificados.
```

### Verificar conectividad:

```powershell
# Test de conexión a SQL Server
Test-NetConnection SQL-SERVER-01 -Port 1433

# Test de conexión a SMTP
Test-NetConnection smtp-mail.outlook.com -Port 587
```

---

## 📅 PASO 5: CREAR TAREA PROGRAMADA (TASK SCHEDULER)

### Opción A: Interfaz gráfica (GUI)

1. Abrir **Programador de tareas** (`taskschd.msc`)
2. **Acción** → **Crear tarea** (no "Crear tarea básica")

#### Pestaña General:
- **Nombre**: `Alertas Siembras Minimarket Caducar`
- **Descripción**: `Ejecuta aplicación de alertas de siembras próximas a caducar. Genera Excel y envía correo.`
- **Cuenta de usuario**: `DOMINIO\svc_minimarket` (o cuenta de servicio)
- ☑️ **Ejecutar aunque el usuario no haya iniciado sesión**
- ☑️ **Ejecutar con los privilegios más altos**
- **Configurar para**: `Windows Server 2016` (o tu versión)

#### Pestaña Desencadenadores:
- Click **Nuevo**
- **Iniciar la tarea**: `Según una programación`
- **Configuración**: `Diariamente`
- **Repetir cada**: `1 días`
- **Hora de inicio**: `07:00:00`
- ☑️ **Habilitado**

#### Pestaña Acciones:
- Click **Nuevo**
- **Acción**: `Iniciar un programa`
- **Programa o script**: `C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe`
- **Iniciar en (opcional)**: `C:\Apps\Minimarket`

#### Pestaña Condiciones:
- ☑️ **Iniciar solo si el equipo está conectado a la red**
- ☐ Detener si el equipo deja de estar conectado a la red

#### Pestaña Configuración:
- ☑️ **Permitir que la tarea se ejecute a petición**
- ☑️ **Ejecutar la tarea lo antes posible después de perder una ejecución programada**
- ☐ Si la tarea genera un error, reiniciar cada: (deshabilitado, ya manejamos errores en el código)
- **Detener la tarea si se ejecuta más de**: `1 hora`

---

### Opción B: PowerShell (automatizado)

Crear archivo `C:\Scripts\ConfigurarTareaProgramada.ps1`:

```powershell
# =============================================
# Script: ConfigurarTareaProgramada.ps1
# Crea la tarea programada para alertas de siembras
# =============================================

# Configuración
$nombreTarea = "Alertas Siembras Minimarket Caducar"
$descripcion = "Ejecuta aplicación de alertas de siembras próximas a caducar. Genera Excel y envía correo."
$rutaEXE = "C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe"
$directorioTrabajo = "C:\Apps\Minimarket"
$horaEjecucion = "07:00:00"
$usuarioEjecucion = "DOMINIO\svc_minimarket"  # AJUSTAR

# Solicitar contraseña del usuario
$credencial = Get-Credential -UserName $usuarioEjecucion -Message "Ingrese contraseña para la cuenta de servicio"

# Crear acción
$accion = New-ScheduledTaskAction `
    -Execute $rutaEXE `
    -WorkingDirectory $directorioTrabajo

# Crear desencadenador (trigger diario a las 07:00)
$desencadenador = New-ScheduledTaskTrigger `
    -Daily `
    -At $horaEjecucion

# Crear principal (usuario con el que se ejecuta)
$principal = New-ScheduledTaskPrincipal `
    -UserId $usuarioEjecucion `
    -LogonType Password `
    -RunLevel Highest

# Configuración adicional
$configuracion = New-ScheduledTaskSettingsSet `
    -AllowStartIfOnBatteries `
    -DontStopIfGoingOnBatteries `
    -StartWhenAvailable `
    -RunOnlyIfNetworkAvailable `
    -ExecutionTimeLimit (New-TimeSpan -Hours 1) `
    -RestartCount 0

# Registrar tarea
try {
    Register-ScheduledTask `
        -TaskName $nombreTarea `
        -Description $descripcion `
        -Action $accion `
        -Trigger $desencadenador `
        -Principal $principal `
        -Settings $configuracion `
        -User $credencial.UserName `
        -Password $credencial.GetNetworkCredential().Password `
        -Force
    
    Write-Host "✅ Tarea programada creada exitosamente: $nombreTarea" -ForegroundColor Green
    Write-Host "   Programada para ejecutar diariamente a las $horaEjecucion" -ForegroundColor Cyan
    
    # Verificar
    Get-ScheduledTask -TaskName $nombreTarea | Select-Object TaskName, State, @{Name="NextRun";Expression={(Get-ScheduledTaskInfo $_).NextRunTime}}
    
} catch {
    Write-Host "❌ Error al crear tarea: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
```

Ejecutar el script:

```powershell
# Como Administrador en el servidor de aplicaciones
Set-ExecutionPolicy Bypass -Scope Process -Force
C:\Scripts\ConfigurarTareaProgramada.ps1
```

---

## 🧪 PASO 6: PRUEBAS

### Prueba 1: Ejecución manual de la tarea

```powershell
# Ejecutar la tarea manualmente
Start-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar"

# Esperar a que termine
Start-Sleep -Seconds 30

# Ver resultado
Get-ScheduledTaskInfo -TaskName "Alertas Siembras Minimarket Caducar" | Select-Object LastRunTime, LastTaskResult

# LastTaskResult = 0 significa éxito
# LastTaskResult != 0 significa error
```

### Prueba 2: Ver logs de la tarea

```powershell
# Ver eventos del Task Scheduler
Get-WinEvent -FilterHashtable @{
    LogName = 'Microsoft-Windows-TaskScheduler/Operational'
    StartTime = (Get-Date).AddHours(-1)
} | Where-Object { $_.Message -like "*Alertas Siembras*" } | 
    Select-Object TimeCreated, Id, LevelDisplayName, Message | 
    Format-Table -AutoSize
```

### Prueba 3: Verificar correo recibido

Revisar inbox de los destinatarios:

✅ **Asunto:** ⚠️ ALERTA: X Siembras próximas a caducar - Minimarket Farmaenlace  
✅ **Cuerpo:** Mensaje simple con resumen  
✅ **Adjunto:** `Siembras_Caducar_YYYYMMDD_HHMMSS.xlsx`  
✅ **Excel con:**
   - Título formateado en azul
   - Fecha y total de registros
   - Tabla con filtros automáticos
   - **ID Farmacia como texto** (preserva "001", "012", etc.)
   - Semáforo de colores en columna "Días Restantes"
   - Leyenda de colores al final
   - Columnas auto-ajustadas

---

## 📋 PASO 7: MONITOREO CONTINUO

### Ver estado de la tarea:

```powershell
# Estado actual
Get-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar" | 
    Select-Object TaskName, State, @{Name="LastRun";Expression={(Get-ScheduledTaskInfo $_).LastRunTime}}, 
    @{Name="NextRun";Expression={(Get-ScheduledTaskInfo $_).NextRunTime}}, 
    @{Name="LastResult";Expression={(Get-ScheduledTaskInfo $_).LastTaskResult}}
```

### Ver historial de ejecuciones (últimas 30):

```powershell
Get-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar" | 
    Get-ScheduledTaskInfo | 
    ForEach-Object {
        Get-WinEvent -FilterHashtable @{
            LogName = 'Microsoft-Windows-TaskScheduler/Operational'
            Id = 102  # Task completed
        } -MaxEvents 30 | 
        Where-Object { $_.Message -like "*Alertas Siembras*" }
    } | Select-Object TimeCreated, Message
```

### Crear alerta en caso de fallo:

```powershell
# Script de monitoreo (ejecutar cada hora)
$tarea = Get-ScheduledTaskInfo -TaskName "Alertas Siembras Minimarket Caducar"

if ($tarea.LastTaskResult -ne 0) {
    # Enviar alerta al equipo de soporte
    Send-MailMessage `
        -To "soporte@farmaenlace.com" `
        -From "monitoreo@farmaenlace.com" `
        -Subject "❌ FALLO: Tarea Alertas Siembras" `
        -Body "La tarea programada falló. Código: $($tarea.LastTaskResult). Última ejecución: $($tarea.LastRunTime)" `
        -SmtpServer "smtp-mail.outlook.com" `
        -Port 587 `
        -UseSsl `
        -Credential (Get-Credential)
}
```

---

## 🔧 COMANDOS ÚTILES DE ADMINISTRACIÓN

```powershell
# Ver información completa de la tarea
Get-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar" | Format-List *

# Deshabilitar temporalmente
Disable-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar"

# Habilitar nuevamente
Enable-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar"

# Modificar hora de ejecución (cambiar a 08:30)
$tarea = Get-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar"
$trigger = $tarea.Triggers[0]
$trigger.StartBoundary = (Get-Date).Date.AddHours(8).AddMinutes(30).ToString("yyyy-MM-dd'T'HH:mm:ss")
Set-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar" -Trigger $trigger

# Eliminar la tarea
Unregister-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar" -Confirm:$false

# Exportar configuración de la tarea (backup)
Export-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar" | Out-File "C:\Backup\TareaAlertasSiembras.xml"

# Importar configuración de la tarea (restaurar)
Register-ScheduledTask -Xml (Get-Content "C:\Backup\TareaAlertasSiembras.xml" | Out-String) -TaskName "Alertas Siembras Minimarket Caducar"
```

---

## 📊 FORMATO DEL EXCEL GENERADO

### Características del archivo Excel:

```
┌─────────────────────────────────────────────────────────────────────────────┐
│ ⚠️ REPORTE DE SIEMBRAS PRÓXIMAS A CADUCAR                                 │ <- Azul, bold, 16pt
├─────────────────────────────────────────────────────────────────────────────┤
│ Fecha del reporte: 15/01/2024 07:00                                        │
│ Total de registros: 25                                                      │
├────┬──────────┬────────┬─────────────┬────────────────┬────────┬───────────┤
│ ID │ Farmacia │ Código │ Descripción │ Fecha Caducidad│ Nivel  │ Días Rest.│ <- Encabezado azul
├────┼──────────┼────────┼─────────────┼────────────────┼────────┼───────────┤
│ 1  │ FAR-01   │ ABC123 │ Producto X  │ 18/01/2024     │ HOGAR  │ 🔴 3 días │
│ 2  │ FAR-02   │ DEF456 │ Producto Y  │ 22/01/2024     │ MINI   │ 🟡 7 días │
│... │ ...      │ ...    │ ...         │ ...            │ ...    │ ...       │
└────┴──────────┴────────┴─────────────┴────────────────┴────────┴───────────┘

Leyenda:
🔴 CRÍTICO      ≤ 5 días
🟡 ADVERTENCIA  6-7 días
```

**Formato profesional:**
- ✅ Filtros automáticos habilitados
- ✅ Paneles congelados (header fijo)
- ✅ Columnas auto-ajustadas
- ✅ Fechas en formato dd/mm/yyyy
- ✅ Colores semaforización: rojo/amarillo
- ✅ Bordes en todas las celdas

---

## 🔐 PERMISOS NECESARIOS

### Usuario de ejecución (ej: DOMINIO\svc_minimarket):

En **Servidor de Aplicaciones**:
- ✅ Permisos de lectura/ejecución en `C:\Apps\Minimarket`
- ✅ Permisos de escritura en `%TEMP%` (para generar Excel temporal)
- ✅ Inicio de sesión como servicio (si es cuenta de servicio)

En **Servidor SQL**:
- ✅ Usuario SQL con permisos EXECUTE en `sp_ObtenerSiembrasPorCaducar`
- ✅ Permisos SELECT en las tablas consultadas

En **Firewall**:
- ✅ Puerto 1433 abierto hacia SQL Server
- ✅ Puerto 587 abierto hacia SMTP (smtp-mail.outlook.com)

---

## 🛠️ TROUBLESHOOTING

### Error: "No se puede encontrar el archivo especificado"

```powershell
# Verificar ruta del ejecutable
Test-Path "C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe"

# Verificar ruta del appsettings.json
Test-Path "C:\Apps\Minimarket\appsettings.json"
```

### Error: "Access Denied" al ejecutar tarea

```powershell
# Verificar permisos del usuario en la carpeta
icacls "C:\Apps\Minimarket"

# Dar permisos explícitos
icacls "C:\Apps\Minimarket" /grant "DOMINIO\svc_minimarket:(OI)(CI)F" /T
```

### Error: "No se puede crear el archivo Excel"

```powershell
# Verificar permisos en carpeta temporal
$env:TEMP  # Ver ruta de carpeta temporal
icacls $env:TEMP | findstr svc_minimarket

# Dar permisos en TEMP
icacls "%TEMP%" /grant "DOMINIO\svc_minimarket:(OI)(CI)M" /T
```

### Error: "EPPlus LicenseContext not set"

Ya está configurado en el código:
```csharp
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
```

Si es uso comercial, necesitas licencia de EPPlus o usar ClosedXML (gratis).

---

## 📈 INDICADORES DE ÉXITO

### Diariamente revisar:

```powershell
# Script de verificación diaria
$tarea = Get-ScheduledTaskInfo -TaskName "Alertas Siembras Minimarket Caducar"

Write-Host "📊 REPORTE DIARIO - Alertas de Siembras" -ForegroundColor Cyan
Write-Host "════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "Última ejecución: $($tarea.LastRunTime)"
Write-Host "Próxima ejecución: $($tarea.NextRunTime)"
Write-Host "Resultado: $(if($tarea.LastTaskResult -eq 0){'✅ ÉXITO'}else{'❌ ERROR: ' + $tarea.LastTaskResult})"
Write-Host "Número de ejecuciones: $($tarea.NumberOfMissedRuns)"
```

---

## 🔄 MODIFICAR CONFIGURACIÓN SIN RECOMPILAR

### Cambiar destinatarios:

```powershell
# Editar appsettings.json en el servidor
notepad C:\Apps\Minimarket\appsettings.json

# Cambiar:
# "EmailTo": "nuevo1@farmaenlace.com,nuevo2@farmaenlace.com"
```

### Cambiar días de anticipación:

```json
"NotificationSettings": {
  "DiasAnticipacion": 15  // Cambiar de 7 a 15 días
}
```

**No requiere recompilación ni reinicio**, aplica en la próxima ejecución.

---

## 📧 EJEMPLO DE CORREO RECIBIDO

**Asunto:**  
⚠️ ALERTA: 25 Siembras próximas a caducar - Minimarket Farmaenlace

**Cuerpo:**
```
⚠️ ALERTA: Siembras de Minimarket Próximas a Caducar

Estimado equipo,

Se han detectado 25 siembra(s) que caducarán en los próximos 7 días 
y requieren atención inmediata.

📎 Por favor revise el archivo Excel adjunto con el detalle completo de:
  • ID de siembra
  • Farmacia/Bodega
  • Código y descripción del producto
  • Fecha de caducidad
  • Días restantes (con código de colores)

Código de colores en el Excel:
  🔴 ROJO (CRÍTICO): 5 días o menos hasta la caducidad
  🟡 AMARILLO (ADVERTENCIA): 6 a 7 días hasta la caducidad

Fecha de generación del reporte: 15/01/2024 07:00
```

**Adjunto:**  
📎 `Siembras_Caducar_20240115_070000.xlsx` (25 KB aprox por 100 registros)

---

## ✅ VENTAJAS DE EXCEL VS HTML

| Aspecto | Tabla HTML | Excel Adjunto |
|---------|-----------|---------------|
| Muchos registros | ❌ Correo muy pesado | ✅ Archivo comprimido |
| Filtros y búsqueda | ❌ No interactivo | ✅ Filtros nativos Excel |
| Exportar datos | ❌ Copiar/pegar manual | ✅ Ya es archivo |
| Análisis adicional | ❌ Limitado | ✅ Fórmulas, gráficos |
| Tamaño email | ❌ Crece con registros | ✅ Tamaño fijo pequeño |
| Profesionalismo | ⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

---

## 🆘 SOPORTE Y CONTACTO

- **Equipo de Sistemas**: sistemas@farmaenlace.com
- **Desarrollo**: desarrollo@farmaenlace.com
- **DBA**: dba@farmaenlace.com

---

**Implementado**: Sistema de Alertas con Task Scheduler + Excel  
**Versión**: 2.0 (con Excel adjunto)  
**Empresa**: Farmaenlace CIA. LTDA.
