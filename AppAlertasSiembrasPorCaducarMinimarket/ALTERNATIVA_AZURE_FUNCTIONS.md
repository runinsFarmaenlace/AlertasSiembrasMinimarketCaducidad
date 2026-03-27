# OPCIÓN 3: AZURE FUNCTIONS (SERVERLESS)
# Migrar la aplicación a Azure Functions con Timer Trigger

## ARQUITECTURA

```
[Azure Functions]                [SQL Server On-Premise]
  Timer Trigger        ----VPN/Private Endpoint----> Base de datos
  (CRON: 0 0 7 * * *)                ↑
        ↓                              |
   Ejecuta función                ConnectionString
        ↓
   Consulta SP
        ↓
   Envía correos
```

---

## VENTAJAS

| Aspecto | Ventaja |
|---------|---------|
| Infraestructura | ✅ Sin servidores que mantener |
| Escalabilidad | ✅ Escala automáticamente |
| Costos | ✅ Pagas solo por ejecución (muy económico para 1 vez/día) |
| Monitoreo | ✅ Application Insights integrado |
| Despliegue | ✅ CI/CD con Azure DevOps o GitHub Actions |
| Modernización | ✅ Arquitectura cloud-native |

---

## PASO 1: CREAR AZURE FUNCTION

### Estructura del proyecto:

```bash
# Crear proyecto de Azure Functions
dotnet new func --name AppAlertasSiembrasFunctions
cd AppAlertasSiembrasFunctions

# Agregar función con Timer Trigger
dotnet add package Microsoft.Azure.Functions.Worker
dotnet add package Microsoft.Extensions.Configuration
dotnet add package System.Data.SqlClient
```

### Código de la función:

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AppAlertasSiembrasFunctions
{
    public class AlertasSiembrasFunction
    {
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly SiembraNotificationService _notificationService;

        public AlertasSiembrasFunction(
            ILoggerFactory loggerFactory, 
            IConfiguration configuration,
            SiembraNotificationService notificationService)
        {
            _logger = loggerFactory.CreateLogger<AlertasSiembrasFunction>();
            _configuration = configuration;
            _notificationService = notificationService;
        }

        [Function("AlertasSiembrasCaducar")]
        public async Task Run(
            [TimerTrigger("0 0 7 * * *")] TimerInfo timerInfo)  // Diario a las 07:00 UTC
        {
            _logger.LogInformation("Iniciando proceso de alertas de siembras...");
            _logger.LogInformation($"Ejecución programada: {timerInfo.ScheduleStatus?.Next}");

            try
            {
                await _notificationService.ProcessNotificationsAsync();
                _logger.LogInformation("✅ Proceso completado exitosamente");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error en proceso de alertas");
                throw;  // Azure Functions reintentará automáticamente
            }
        }
    }
}
```

### Program.cs para Azure Functions:

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        
        // Registrar dependencias (igual que en console app)
        services.AddScoped<IEmailSender, ADEnvioCorreoAdapter>();
        services.AddScoped<SiembraNotificationService>();
    })
    .Build();

host.Run();
```

---

## PASO 2: CONFIGURACIÓN EN AZURE

### Application Settings (equivalente a appsettings.json):

```json
{
  "ConnectionStrings__MinimarketConnection": "Server=SQL-SERVER-ONPREM;Database=...;User Id=...;Password=...;",
  "EmailSettings__SmtpServer": "smtp-mail.outlook.com",
  "EmailSettings__SmtpPassword": "Yuqu3364",
  "EmailSettings__SmtpUser": "abastecimiento@farmaenlace.com",
  "EmailSettings__EmailFrom": "abastecimiento@farmaenlace.com",
  "EmailSettings__EmailTo": "inventario@farmaenlace.com,minimarket@farmaenlace.com",
  "NotificationSettings__DiasAnticipacion": "7",
  "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
  "AzureWebJobsStorage": "UseDevelopmentStorage=true"
}
```

### CRON Expression para Timer:

| Expresión | Descripción |
|-----------|-------------|
| `0 0 7 * * *` | Todos los días a las 07:00 UTC |
| `0 0 12 * * *` | Todos los días a las 12:00 UTC (07:00 Ecuador GMT-5) |
| `0 0 7 * * 1-5` | Lunes a viernes a las 07:00 |

⚠️ **Importante**: Azure Functions usa **UTC**. Ajusta según tu zona horaria.

---

## PASO 3: CONECTIVIDAD SQL SERVER ON-PREMISE

### Opción A: Azure VPN Gateway (seguro)

```
[Azure Function] ---VPN Site-to-Site---> [Red Corporativa] ---> [SQL Server]
```

### Opción B: Azure Private Endpoint

```
[Azure Function] ---Virtual Network---> [Private Endpoint] ---> [SQL Server]
```

### Opción C: SQL Server en Azure VM (más fácil)

```
[Azure Function] ---Red Virtual Azure---> [SQL Server en Azure VM]
```

### Opción D: Exponer SQL con IP pública (NO RECOMENDADO)

```
[Azure Function] ---Internet---> [Firewall corporativo] ---> [SQL Server]
```

---

## PASO 4: DESPLIEGUE

```bash
# Publicar a Azure
az login
az functionapp publish nombre-function-app --resource-group rg-farmaenlace
```

---

## PASO 5: ELIMINAR SQL AGENT JOB (OPCIONAL)

```sql
-- Ya no es necesario el Job si usas Azure Functions
EXEC msdb.dbo.sp_delete_job @job_name = N'job_abst_AlertasSiembrasCaducar'
```

---

## COSTOS ESTIMADOS (Azure Functions Consumption Plan)

- **Ejecuciones**: 30 al mes (1/día) = **GRATIS** (incluye 1 millón de ejecuciones)
- **Tiempo ejecución**: ~10 segundos/ejecución = **GRATIS**
- **Application Insights**: ~5GB logs/mes = **~$2 USD/mes**

**Total estimado**: < $5 USD/mes

---

## CUÁNDO USAR ESTA OPCIÓN

- ✅ Tu empresa está adoptando Azure
- ✅ Quieres modernizar la arquitectura
- ✅ Necesitas separación total de SQL Server
- ✅ Quieres monitoreo avanzado (Application Insights)
- ✅ Tienes conectividad Azure → On-Premise (VPN/ExpressRoute)

---

## COMPARACIÓN DE OPCIONES

| Característica | SQL Agent Job | Task Scheduler | PowerShell Remoting | Azure Functions |
|----------------|---------------|----------------|---------------------|-----------------|
| Facilidad setup | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐ |
| Mantenimiento | ⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐⭐⭐ |
| Costos | GRATIS | GRATIS | GRATIS | ~$5/mes |
| Monitoreo | ⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐⭐⭐ |
| Escalabilidad | ⭐⭐ | ⭐⭐⭐ | ⭐⭐ | ⭐⭐⭐⭐⭐ |
| Separación BD/App | ❌ | ✅ | ⚠️ | ✅ |

---

**RECOMENDACIÓN FINAL**: 
- **Corto plazo**: Usa **Task Scheduler** (Opción 1) - más simple
- **Largo plazo**: Migra a **Azure Functions** (Opción 3) - arquitectura moderna
