# OPCIÓN 1: WINDOWS TASK SCHEDULER
# Para ejecutar el .exe desde otro servidor (no el de SQL Server)

## ARQUITECTURA

```
[Servidor SQL Server]          [Servidor de Aplicaciones]
     (Base de datos)    <----     .exe + Task Scheduler
          ↑                              ↓
          |                         Se conecta remotamente
          |                         Ejecuta SP
          |                         Envía correos
          └─── ConnectionString ────┘
```

---

## PASOS DE CONFIGURACIÓN

### 1. Copiar el ejecutable al servidor de aplicaciones

```powershell
# En servidor de aplicaciones (ej: APP-SERVER-01)
# Crear carpeta
New-Item -Path "C:\Apps\Minimarket" -ItemType Directory -Force

# Copiar desde tu máquina de desarrollo
Copy-Item "C:\Publish\AppSiembras\*" -Destination "\\APP-SERVER-01\C$\Apps\Minimarket\" -Recurse
```

### 2. Configurar appsettings.json con conexión remota

```json
{
  "ConnectionStrings": {
    "MinimarketConnection": "Server=SQL-SERVER-01;Database=MinimarketDB;User Id=app_minimarket;Password=SecurePass123;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "EmailSettings": {
    "SmtpServer": "smtp-mail.outlook.com",
    "SmtpPassword": "Yuqu3364",
    "SmtpUser": "abastecimiento@farmaenlace.com",
    "EmailFrom": "abastecimiento@farmaenlace.com",
    "EmailTo": "inventario@farmaenlace.com,minimarket@farmaenlace.com"
  },
  "NotificationSettings": {
    "DiasAnticipacion": 7
  }
}
```

### 3. Crear Tarea Programada en Windows

**Opción A: Desde GUI (Task Scheduler)**

1. Abrir `taskschd.msc` en el servidor de aplicaciones
2. **Crear Tarea Básica** → Siguiente
3. **Nombre**: `Alertas Siembras Minimarket Caducar`
4. **Desencadenador**: Diariamente a las 07:00
5. **Acción**: Iniciar un programa
   - Programa: `C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe`
   - Directorio inicial: `C:\Apps\Minimarket`
6. **Configuración adicional**:
   - Ejecutar con: Usuario con permisos (ej: dominio\svc_minimarket)
   - Ejecutar aunque el usuario no haya iniciado sesión: ✅
   - Ejecutar con privilegios más altos: ✅

**Opción B: Desde PowerShell (automatizado)**

```powershell
# Crear tarea programada desde PowerShell
$action = New-ScheduledTaskAction -Execute "C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe" -WorkingDirectory "C:\Apps\Minimarket"

$trigger = New-ScheduledTaskTrigger -Daily -At 7:00AM

$principal = New-ScheduledTaskPrincipal -UserId "DOMINIO\svc_minimarket" -LogonType Password -RunLevel Highest

$settings = New-ScheduledTaskSettingsSet `
    -AllowStartIfOnBatteries `
    -DontStopIfGoingOnBatteries `
    -StartWhenAvailable `
    -RunOnlyIfNetworkAvailable `
    -ExecutionTimeLimit (New-TimeSpan -Hours 1)

Register-ScheduledTask `
    -TaskName "Alertas Siembras Minimarket Caducar" `
    -Action $action `
    -Trigger $trigger `
    -Principal $principal `
    -Settings $settings `
    -Description "Ejecuta aplicación de alertas de siembras próximas a caducar. Consulta SP en SQL Server y envía correos."
```

### 4. Probar ejecución manual

```powershell
# Ejecutar tarea manualmente
Start-ScheduledTask -TaskName "Alertas Siembras Minimarket Caducar"

# Verificar resultado
Get-ScheduledTaskInfo -TaskName "Alertas Siembras Minimarket Caducar" | Select-Object LastRunTime, LastTaskResult
```

### 5. Verificar logs de ejecución

```powershell
# Ver historial de ejecuciones (últimos 7 días)
Get-WinEvent -FilterHashtable @{
    LogName = 'Microsoft-Windows-TaskScheduler/Operational'
    Id = 100,102,110,111
} -MaxEvents 50 | Where-Object { $_.Message -like "*Alertas Siembras*" }
```

---

## VENTAJAS DE ESTA OPCIÓN

| Aspecto | Ventaja |
|---------|---------|
| Seguridad | ✅ SQL Server no ejecuta código externo |
| Separación | ✅ Servidor BD solo para BD, servidor App para aplicaciones |
| Debugging | ✅ Más fácil ver logs y errores en servidor de app |
| Permisos | ✅ No requiere permisos xp_cmdshell en SQL |
| Escalabilidad | ✅ Puedes mover la app sin tocar SQL Server |

---

## DESVENTAJAS

| Aspecto | Desventaja |
|---------|-----------|
| Monitoreo | ⚠️ Monitoreo distribuido (Task Scheduler + SQL logs) |
| Dependencia de red | ⚠️ Requiere conectividad constante SQL-App |

---

## PRERREQUISITOS DE RED

```
[Servidor Aplicaciones] ----puerto 1433----> [SQL Server]
                       ----puerto 587-----> [SMTP Server]
```

Verificar conectividad:

```powershell
# Desde servidor de aplicaciones
Test-NetConnection SQL-SERVER-01 -Port 1433
Test-NetConnection smtp-mail.outlook.com -Port 587
```

---

**RECOMENDACIÓN**: Esta es la opción más común en entornos empresariales con separación de capas (BD/App).
