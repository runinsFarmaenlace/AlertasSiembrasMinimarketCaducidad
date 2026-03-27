# 🚀 GUÍA DE DESPLIEGUE
# Sistema de Alertas de Siembras por Caducar - Minimarket Farmaenlace

---

## 📋 TABLA DE CONTENIDOS

1. [Prerrequisitos](#prerrequisitos)
2. [Estructura del Proyecto](#estructura-del-proyecto)
3. [Instalación - Base de Datos](#instalación---base-de-datos)
4. [Configuración - Aplicación .NET](#configuración---aplicación-net)
5. [Compilación y Publicación](#compilación-y-publicación)
6. [Creación del SQL Agent Job](#creación-del-sql-agent-job)
7. [Pruebas](#pruebas)
8. [Monitoreo y Logs](#monitoreo-y-logs)
9. [Troubleshooting](#troubleshooting)

---

## ✅ PRERREQUISITOS

### Servidor de Base de Datos
- ✅ SQL Server 2016 o superior
- ✅ SQL Server Agent habilitado y en ejecución
- ✅ Usuario con permisos para crear y ejecutar:
  - Stored Procedures en esquema `abst`
  - SQL Agent Jobs
- ✅ Acceso a las tablas:
  - `abst.tbl_SiembraInventario_det`
  - `tbl_articulos`
  - `tbl_niveles`
  - `dbo.SI_Articulo_Complemento`
  - `dbo.SI_Responsable_Articulo`
  - `Oficina`

### Servidor de Aplicación
- ✅ Windows Server 2016 o superior
- ✅ .NET 8 Runtime instalado ([Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0))
- ✅ Acceso de red al servidor SQL Server
- ✅ Acceso de red al servidor SMTP de Farmaenlace
- ✅ Usuario de Windows con permisos para ejecutar aplicaciones

### Configuración de Red
- ✅ Puerto 1433 (SQL Server) abierto entre servidores
- ✅ Puerto SMTP (25/587/465) abierto hacia servidor de correo

---

## 📂 ESTRUCTURA DEL PROYECTO

```
AppAlertasSiembrasPorCaducarMinimarket/
│
├── Program.cs                          # Punto de entrada con DI Container
├── appsettings.json                    # ⚙️ CONFIGURACIÓN PRINCIPAL
│
├── Interfaces/
│   └── IEmailSender.cs                 # Abstracción para envío de correos
│
├── Adapters/
│   └── ADEnvioCorreoAdapter.cs         # Wrapper de ADEnvioCorreo
│
├── Services/
│   └── SiembraNotificationService.cs   # Lógica de negocio del proceso
│
├── External/
│   └── ADEnvioCorreo.cs                # ✅ Clase REAL de Farmaenlace
│
└── Database/
    ├── sp_ObtenerSiembrasPorCaducar.sql    # Stored Procedure
    └── job_AlertasSiembrasCaducar.sql      # Script del SQL Agent Job
```

---

## 🗄️ INSTALACIÓN - BASE DE DATOS

### 1. Crear el Stored Procedure

Ejecutar el script `Database/pa_ObtenerSiembrasPorCaducar.sql` en SQL Server Management Studio:

```sql
-- Conectar a la base de datos objetivo
USE [TU_BASE_DE_DATOS]
GO

-- Ejecutar el script completo del SP
-- El SP se creará en el esquema: [abst].[pa_ObtenerSiembrasPorCaducar]
```

### 2. Otorgar permisos de ejecución

```sql
-- Otorgar permisos al usuario de la aplicación
GRANT EXECUTE ON [abst].[pa_ObtenerSiembrasPorCaducar] TO [usuario_app_minimarket];
GO
```

### 3. Probar el Stored Procedure

```sql
-- Prueba con días por defecto (7)
EXEC [abst].[pa_ObtenerSiembrasPorCaducar];

-- Prueba con parámetro personalizado
EXEC [abst].[pa_ObtenerSiembrasPorCaducar] @dias_anticipacion = 15;
```

**Resultado esperado**: Conjunto de registros con columnas:
- `IdFarmacia` (VARCHAR - preserva ceros iniciales), `Farmacia`, `Codigo`, `Descripcion`, `FechaCaducidad`, `Nivel`, `DiasRestantes`

---

## ⚙️ CONFIGURACIÓN - APLICACIÓN .NET

### 1. Configurar appsettings.json

Abrir `appsettings.json` y configurar los valores reales:

```json
{
  "ConnectionStrings": {
    "MinimarketConnection": "Server=SERVIDOR_SQL;Database=TU_BASE_DATOS;User Id=usuario_app;Password=password_seguro;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "EmailSettings": {
    "SmtpServer": "xxxx",
    "SmtpPassword": "ssss",
    "SmtpUser": "aaaa@aaaaa.com",
    "EmailFrom": "aaa@aaaa.com",
    "EmailTo": "aaaa@aaaa.com,aaa@aaaa.com,aaa@aaaa.com"
  },
  "NotificationSettings": {
    "DiasAnticipacion": 7
  }
}
```

#### Parámetros configurables (Open/Closed Principle):

| Parámetro | Descripción | Ejemplo |
|-----------|-------------|---------|
| `MinimarketConnection` | Cadena de conexión a SQL Server | `Server=...;Database=...` |
| `SmtpServer` | Servidor SMTP de Farmaenlace | `xxxxx` |
| `SmtpPassword` | Contraseña SMTP | `********` |
| `SmtpUser` | Usuario SMTP | `aaaa@aaaaa.com` |
| `EmailFrom` | Remitente del correo | `aa@aaaa.com` |
| `EmailTo` | Destinatarios (separados por coma) | `user1@...,user2@...` |
| `DiasAnticipacion` | Días de anticipación para alertar | `7` (default) |


---

## 🏗️ COMPILACIÓN Y PUBLICACIÓN

### 1. Compilar la aplicación

```powershell
# Restaurar paquetes NuGet
dotnet restore

# Compilar en modo Release
dotnet build --configuration Release
```

### 2. Publicar para despliegue

```powershell
# Publicar self-contained (incluye .NET Runtime)
dotnet publish --configuration Release --runtime win-x64 --self-contained true -o C:\Publish\AppSiembras

# O publicar framework-dependent (requiere .NET 8 instalado en servidor)
dotnet publish --configuration Release --runtime win-x64 --self-contained false -o C:\Publish\AppSiembras
```

### 3. Copiar archivos al servidor

Copiar toda la carpeta de publicación a la ruta del servidor:

```
Origen:  C:\Publish\AppSiembras\*
Destino: \\SERVIDOR\C$\Apps\Minimarket\
```

**Archivos críticos a verificar:**
- ✅ `AppAlertasSiembrasPorCaducarMinimarket.exe`
- ✅ `appsettings.json` (con configuración de producción)
- ✅ `*.dll` (todas las dependencias)

---

## 🤖 CREACIÓN DEL SQL AGENT JOB

### 1. Ejecutar script del Job

Conectar a SQL Server Management Studio y ejecutar `Database/job_AlertasSiembrasCaducar.sql`

### 2. Ajustar la ruta del ejecutable

En el script, modificar la línea 62:

```sql
@command=N'"C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe"'
```

Cambiar por la **ruta real** donde se copió el ejecutable en el servidor.

### 3. Configurar notificaciones de error (opcional)

Si tienes configurado Database Mail en SQL Server:

```sql
-- Configurar operador para recibir alertas
EXEC msdb.dbo.sp_update_job 
    @job_name = N'job_abst_AlertasSiembrasCaducar',
    @notify_email_operator_name = N'OperadorDBA'
```

### 4. Verificar creación del Job

```sql
-- Ver Job creado
SELECT * FROM msdb.dbo.sysjobs 
WHERE name = 'job_abst_AlertasSiembrasCaducar'

-- Ver programación
SELECT * FROM msdb.dbo.sysjobschedules sjs
INNER JOIN msdb.dbo.sysschedules ss ON sjs.schedule_id = ss.schedule_id
WHERE sjs.job_id = (SELECT job_id FROM msdb.dbo.sysjobs WHERE name = 'job_abst_AlertasSiembrasCaducar')
```

---

## 🧪 PRUEBAS

### Prueba 1: Ejecución manual del ejecutable

Desde el servidor, abrir PowerShell y ejecutar:

```powershell
cd C:\Apps\Minimarket
.\AppAlertasSiembrasPorCaducarMinimarket.exe
```

**Salida esperada:**
```
═══════════════════════════════════════════════════════════
   Sistema de Alertas de Siembras por Caducar
   Minimarket Farmaenlace
═══════════════════════════════════════════════════════════

🚀 Iniciando proceso de notificación de siembras...
📅 Fecha de ejecución: 2024-XX-XX 07:00:00
⚙️ Días de anticipación: 7
📧 Destinatarios: inventario@farmaenlace.com,...
⚠️ Se encontraron X siembra(s) próxima(s) a caducar.
✅ Correo enviado exitosamente a: ...
✅ Proceso completado exitosamente. X registros notificados.
═══════════════════════════════════════════════════════════
   Proceso finalizado exitosamente
═══════════════════════════════════════════════════════════
```

### Prueba 2: Ejecución manual del SQL Agent Job

```sql
-- Ejecutar Job manualmente
EXEC msdb.dbo.sp_start_job @job_name = N'job_abst_AlertasSiembrasCaducar'

-- Esperar 30 segundos y consultar resultado
WAITFOR DELAY '00:00:30'

-- Ver historial de ejecución
EXEC msdb.dbo.sp_help_jobhistory 
    @job_name = N'job_abst_AlertasSiembrasCaducar',
    @mode = 'FULL'
```

**Estado esperado**: `run_status = 1` (Success)

### Prueba 3: Verificar correo recibido

Revisar bandeja de entrada de los destinatarios configurados:

✅ **Asunto:** ⚠️ ALERTA: X Siembras próximas a caducar - Minimarket Farmaenlace  
✅ **Formato:** Tabla HTML con estilos  
✅ **Semáforo:** Días ≤ 5 en rojo, 6-7 en amarillo  
✅ **Columnas:** ID, Farmacia, Código, Descripción, Fecha Caducidad, Nivel, Días Restantes

---

## 📊 MONITOREO Y LOGS

### Logs de SQL Server Agent

```sql
-- Ver últimas 50 ejecuciones del Job
SELECT TOP 50
    j.name AS JobName,
    h.step_name AS StepName,
    h.run_date,
    h.run_time,
    h.run_duration,
    CASE h.run_status
        WHEN 0 THEN 'Failed'
        WHEN 1 THEN 'Succeeded'
        WHEN 2 THEN 'Retry'
        WHEN 3 THEN 'Canceled'
        ELSE 'Unknown'
    END AS Status,
    h.message
FROM msdb.dbo.sysjobhistory h
INNER JOIN msdb.dbo.sysjobs j ON h.job_id = j.job_id
WHERE j.name = 'job_abst_AlertasSiembrasCaducar'
ORDER BY h.run_date DESC, h.run_time DESC
```

### Logs de la Aplicación

La aplicación escribe logs en `Console.WriteLine`. Para capturarlos:

**Opción 1 - Redirigir a archivo:**
```powershell
C:\Apps\Minimarket\AppAlertasSiembrasPorCaducarMinimarket.exe > C:\Apps\Minimarket\Logs\log_$(Get-Date -Format 'yyyyMMdd_HHmmss').txt 2>&1
```

**Opción 2 - Habilitar logging en SQL Agent:**
```sql
-- Habilitar log de output en el Step del Job
EXEC msdb.dbo.sp_update_jobstep 
    @job_name = N'job_abst_AlertasSiembrasCaducar',
    @step_id = 1,
    @flags = 2  -- Escribir output a tabla de historial
```

---

## 🛠️ TROUBLESHOOTING

### Error: "ConnectionString 'MinimarketConnection' no configurada"

**Causa:** `appsettings.json` no está en el mismo directorio que el `.exe` o tiene formato incorrecto.

**Solución:**
1. Verificar que `appsettings.json` existe en `C:\Apps\Minimarket\`
2. Validar formato JSON con [jsonlint.com](https://jsonlint.com)
3. Verificar que el `.csproj` tenga:
   ```xml
   <None Update="appsettings.json">
     <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
   </None>
   ```

---

### Error: "SmtpPassword no configurado"

**Causa:** Falta configuración SMTP en `appsettings.json`

**Solución:**
```json
"EmailSettings": {
  "SmtpServer": "smtp.farmaenlace.com",
  "SmtpPassword": "password_real_aqui",
  "SmtpUser": "alertas@farmaenlace.com",
  "EmailFrom": "alertas@farmaenlace.com",
  "EmailTo": "inventario@farmaenlace.com"
}
```

---

### Error: SQL Agent Job falla con código de salida 1

**Causa:** Excepción no controlada en la aplicación.

**Solución:**
1. Ejecutar manualmente el `.exe` desde PowerShell para ver el error exacto
2. Revisar historial del Job:
   ```sql
   EXEC msdb.dbo.sp_help_jobhistory @job_name = N'job_abst_AlertasSiembrasCaducar'
   ```
3. Verificar permisos del usuario de SQL Agent para ejecutar el `.exe`

---

### No se reciben correos pero el Job marca éxito

**Causa:** ADEnvioCorreo retorna un mensaje diferente a "OK".

**Solución:**
1. Ejecutar manualmente el `.exe` y revisar output de consola
2. Verificar:
   - Servidor SMTP accesible desde el servidor
   - Credenciales SMTP correctas
   - Destinatarios válidos
3. Prueba de conectividad SMTP:
   ```powershell
   Test-NetConnection smtp.farmaenlace.com -Port 587
   ```

---

## 🔄 MODIFICAR CONFIGURACIÓN SIN RECOMPILAR

### Cambiar días de anticipación (ej: de 7 a 15 días)

Editar `appsettings.json` en el servidor:

```json
"NotificationSettings": {
  "DiasAnticipacion": 15
}
```

**No requiere recompilación**, el cambio aplica en la próxima ejecución.

### Agregar/quitar destinatarios

Editar `appsettings.json`:

```json
"EmailSettings": {
  "EmailTo": "aa@aaa.com,aaa@aaa.com,aaa@aa.com"
}
```

**No requiere recompilación**, el cambio aplica en la próxima ejecución.

### Cambiar hora de ejecución del Job

```sql
-- Cambiar de 07:00 a 08:30
EXEC msdb.dbo.sp_update_schedule 
    @name = N'pro_AlertasSiembrasDiaria_01',
    @active_start_time = 83000  -- 08:30:00 en formato HHMMSS
```

---

## 📈 INDICADORES DE ÉXITO

| Indicador | Métrica | Objetivo |
|-----------|---------|----------|
| Ejecución diaria | Run Status = 1 | 100% |
| Tiempo de ejecución | < 2 minutos | 95% |
| Correos enviados cuando hay datos | Resultado = "OK" | 100% |
| Disponibilidad del Job | Enabled = 1 | 100% |

---

## 🆘 SOPORTE

Para soporte técnico contactar a:
- **Equipo de Desarrollo**: desarrollo@farmaenlace.com
- **DBA**: dba@farmaenlace.com

---

**Documentación generada para**: Sistema de Alertas de Siembras Minimarket  
**Versión**: 1.0  
**Fecha**: 2024  
**Empresa**: Farmaenlace CIA. LTDA.
