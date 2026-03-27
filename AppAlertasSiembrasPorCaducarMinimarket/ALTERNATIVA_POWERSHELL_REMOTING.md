# OPCIÓN 2: POWERSHELL REMOTING
# SQL Agent Job ejecuta PowerShell que invoca remotamente el .exe en otro servidor

## ARQUITECTURA

```
[Servidor SQL Server]                    [Servidor de Aplicaciones]
   SQL Agent Job                              .exe instalado
        ↓                                          ↑
   Ejecuta script.ps1 ----PowerShell Remoting----┘
   (local)                  (Invoke-Command)
```

---

## VENTAJAS

- ✅ Centralizado: todo se programa desde SQL Agent
- ✅ Monitoreo unificado en SQL Server
- ✅ El .exe puede estar en servidor separado

## DESVENTAJAS

- ⚠️ Requiere configurar PowerShell Remoting (WinRM)
- ⚠️ Requiere credenciales de red con permisos
- ⚠️ Más complejo de configurar

---

## PASO 1: CONFIGURAR POWERSHELL REMOTING

### En el servidor de aplicaciones (APP-SERVER-01):

```powershell
# Ejecutar como Administrador
Enable-PSRemoting -Force

# Configurar TrustedHosts (si no están en el mismo dominio)
Set-Item WSMan:\localhost\Client\TrustedHosts -Value "SQL-SERVER-01" -Force

# Verificar configuración
Test-WSMan
```

### En el servidor SQL (SQL-SERVER-01):

```powershell
# Ejecutar como Administrador
Set-Item WSMan:\localhost\Client\TrustedHosts -Value "APP-SERVER-01" -Force

# Probar conexión remota
$cred = Get-Credential  # Usuario con permisos en APP-SERVER-01
Invoke-Command -ComputerName APP-SERVER-01 -Credential $cred -ScriptBlock { Get-Date }
```

---

## PASO 2: CREAR SCRIPT POWERSHELL

Crear archivo `C:\Scripts\EjecutarAlertasSiembrasRemoto.ps1` **en el servidor SQL**:

```powershell
# =============================================
# Script: EjecutarAlertasSiembrasRemoto.ps1
# Descripción: Ejecuta remotamente la aplicación de alertas
#              en el servidor de aplicaciones
# =============================================

param(
    [string]$ServidorRemoto = "APP-SERVER-01",
    [string]$RutaEXE = "C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe"
)

try {
    Write-Host "🚀 Iniciando ejecución remota en $ServidorRemoto..." -ForegroundColor Cyan
    
    # Crear credencial segura (usar cuenta de servicio)
    # OPCIÓN A: Credencial almacenada en Windows Credential Manager
    $usuario = "DOMINIO\svc_minimarket"
    $passwordSecure = ConvertTo-SecureString "PasswordSeguro123" -AsPlainText -Force
    $credencial = New-Object System.Management.Automation.PSCredential($usuario, $passwordSecure)
    
    # OPCIÓN B: Usar credencial del contexto actual (si SQL Agent corre con usuario de dominio)
    # $credencial = Get-Credential  # No usar en Job automatizado
    
    # Ejecutar comando remoto
    $resultado = Invoke-Command -ComputerName $ServidorRemoto -Credential $credencial -ScriptBlock {
        param($rutaEXE)
        
        Write-Host "Ejecutando: $rutaEXE"
        
        # Cambiar al directorio del ejecutable
        Set-Location (Split-Path $rutaEXE -Parent)
        
        # Ejecutar y capturar salida
        $output = & $rutaEXE 2>&1
        
        # Retornar código de salida y output
        return @{
            ExitCode = $LASTEXITCODE
            Output = $output
        }
    } -ArgumentList $RutaEXE
    
    # Evaluar resultado
    if ($resultado.ExitCode -eq 0) {
        Write-Host "✅ Ejecución exitosa en $ServidorRemoto" -ForegroundColor Green
        Write-Host "Output:" -ForegroundColor Gray
        Write-Host $resultado.Output
        exit 0
    } else {
        Write-Host "❌ Error en ejecución remota. Código: $($resultado.ExitCode)" -ForegroundColor Red
        Write-Host "Output:" -ForegroundColor Gray
        Write-Host $resultado.Output
        exit 1
    }
    
} catch {
    Write-Host "❌ Excepción en script remoto: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host $_.ScriptStackTrace
    exit 1
}
```

---

## PASO 3: MODIFICAR SQL AGENT JOB

Crear archivo `Database/job_AlertasSiembras_PowerShellRemoto.sql`:

```sql
-- =============================================
-- SQL AGENT JOB CON POWERSHELL REMOTING
-- Ejecuta script PS que invoca el .exe remotamente
-- =============================================

USE [msdb]
GO

-- Eliminar Job si existe
IF EXISTS (SELECT job_id FROM msdb.dbo.sysjobs_view WHERE name = N'job_abst_AlertasSiembrasCaducar')
BEGIN
    EXEC msdb.dbo.sp_delete_job @job_name=N'job_abst_AlertasSiembrasCaducar', @delete_unused_schedule=1
END
GO

BEGIN TRANSACTION

DECLARE @ReturnCode INT = 0
DECLARE @jobId BINARY(16)

-- Crear Job
EXEC @ReturnCode = msdb.dbo.sp_add_job 
    @job_name=N'job_abst_AlertasSiembrasCaducar', 
    @enabled=1, 
    @notify_level_eventlog=0, 
    @notify_level_email=2,
    @description=N'Job que ejecuta remotamente la aplicación de alertas de siembras mediante PowerShell Remoting.', 
    @category_name=N'[Uncategorized (Local)]', 
    @owner_login_name=N'sa',
    @job_id = @jobId OUTPUT

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- Crear Step con PowerShell
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep 
    @job_id=@jobId, 
    @step_name=N'pas_EjecutarPowerShellRemoto_01', 
    @step_id=1, 
    @cmdexec_success_code=0, 
    @on_success_action=1,
    @on_fail_action=2,
    @retry_attempts=2,
    @retry_interval=5,
    @subsystem=N'PowerShell',           -- Usar subsistema PowerShell
    @command=N'C:\Scripts\EjecutarAlertasSiembrasRemoto.ps1 -ServidorRemoto "APP-SERVER-01" -RutaEXE "C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe"',
    @flags=0

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- Crear Schedule
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule 
    @job_id=@jobId, 
    @name=N'pro_AlertasSiembrasDiaria_01', 
    @enabled=1, 
    @freq_type=4,
    @freq_interval=1,
    @freq_subday_type=1,
    @active_start_time=70000,           -- 07:00:00
    @active_end_time=235959

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

-- Asignar al servidor
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver 
    @job_id = @jobId, 
    @server_name = N'(local)'

IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

COMMIT TRANSACTION
PRINT '✅ Job con PowerShell Remoting creado exitosamente'
GOTO EndSave

QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
    PRINT '❌ Error al crear el Job'
EndSave:
GO
```

---

## PASO 4: CONFIGURAR CREDENCIALES SEGURAS

### Opción A: Usar Windows Credential Manager

```powershell
# En servidor SQL, guardar credencial de forma segura
cmdkey /add:APP-SERVER-01 /user:DOMINIO\svc_minimarket /pass:PasswordSeguro123

# Modificar script para leer credencial guardada
# (requiere módulo CredentialManager)
```

### Opción B: SQL Server Credential (si aplica)

```sql
-- Crear credencial en SQL Server
CREATE CREDENTIAL [PowerShellRemotingCred]
WITH IDENTITY = 'DOMINIO\svc_minimarket',
SECRET = 'PasswordSeguro123';
GO
```

---

## PASO 5: PERMISOS NECESARIOS

### En servidor de aplicaciones (APP-SERVER-01):

```powershell
# Agregar usuario al grupo de administradores remotos de PowerShell
Add-LocalGroupMember -Group "Remote Management Users" -Member "DOMINIO\svc_minimarket"

# O dar permisos específicos de WinRM
Set-PSSessionConfiguration -Name Microsoft.PowerShell -ShowSecurityDescriptorUI
```

### Firewall:

```powershell
# Habilitar WinRM en firewall (puerto 5985 HTTP, 5986 HTTPS)
Enable-NetFirewallRule -DisplayName "Windows Remote Management (HTTP-In)"
```

---

## PRUEBAS

### Prueba 1: Conectividad PowerShell Remoting

```powershell
# Desde servidor SQL
$cred = Get-Credential  # DOMINIO\svc_minimarket
Invoke-Command -ComputerName APP-SERVER-01 -Credential $cred -ScriptBlock { 
    hostname
    Get-Date 
}
```

### Prueba 2: Ejecución remota del .exe

```powershell
# Desde servidor SQL
C:\Scripts\EjecutarAlertasSiembrasRemoto.ps1 -ServidorRemoto "APP-SERVER-01"
```

### Prueba 3: Ejecución del Job

```sql
-- Ejecutar Job manualmente
EXEC msdb.dbo.sp_start_job @job_name = N'job_abst_AlertasSiembrasCaducar'

-- Ver resultado
EXEC msdb.dbo.sp_help_jobhistory @job_name = N'job_abst_AlertasSiembrasCaducar'
```

---

## TROUBLESHOOTING

### Error: "Access Denied" en PowerShell Remoting

```powershell
# Verificar que WinRM está habilitado
Test-WSMan -ComputerName APP-SERVER-01

# Verificar permisos
Enter-PSSession -ComputerName APP-SERVER-01 -Credential (Get-Credential)
```

### Error: "Cannot connect to WS-Management"

```powershell
# En servidor de aplicaciones
winrm quickconfig
Restart-Service WinRM
```

---

**CUÁNDO USAR ESTA OPCIÓN**: 
- ✅ Necesitas mantener el monitoreo centralizado en SQL Agent
- ✅ El .exe DEBE estar en otro servidor
- ✅ Tu infraestructura ya usa PowerShell Remoting
- ⚠️ Requiere configuración adicional de seguridad
