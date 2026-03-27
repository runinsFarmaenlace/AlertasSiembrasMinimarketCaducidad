# DIAGRAMA DE FLUJO - Sistema de Alertas de Siembras por Caducar

## Flujo Completo del Sistema

```mermaid
flowchart TD
    Start([Inicio: SQL Agent Job<br/>Diariamente a las 07:00]) --> ExecuteExe[Ejecuta Console App<br/>AppAlertasSiembrasPorCaducarMinimarket.exe]
    
    ExecuteExe --> LoadConfig[Cargar configuración<br/>desde appsettings.json]
    
    LoadConfig --> InitDI[Inicializar Dependency Injection<br/>IEmailSender, SiembraNotificationService]
    
    InitDI --> CallService[Llamar a<br/>SiembraNotificationService.ProcessNotificationsAsync]
    
    CallService --> CallSP[Ejecutar SP:<br/>sp_ObtenerSiembrasPorCaducar<br/>@dias_anticipacion = 7]
    
    CallSP --> QueryDB[(Consulta BD:<br/>tbl_SiembraInventario_det + JOINs<br/>Filtros: Estado A, CONSUMO,<br/>MINI MARKET/HOGAR)]
    
    QueryDB --> HasRecords{¿Hay registros<br/>próximos a caducar?}
    
    HasRecords -->|NO| LogNoRecords[Log: Sin siembras<br/>por vencer en los próximos 7 días]
    LogNoRecords --> EndSuccess([Fin exitoso])
    
    HasRecords -->|SÍ| BuildHTML[Construir HTML:<br/>BuildHtmlTable DataTable]
    
    BuildHTML --> ApplySemaphore[Aplicar semáforo de colores:<br/>≤ 5 días = 🔴 ROJO<br/>6-7 días = 🟡 AMARILLO]
    
    ApplySemaphore --> PrepareEmail[Preparar correo:<br/>Subject: ALERTA: Siembras próximas a caducar<br/>Body: Tabla HTML con siembras]
    
    PrepareEmail --> SendEmail[ADEnvioCorreoAdapter.SendAsync<br/>Envía a destinatarios configurados]
    
    SendEmail --> CallADEnvio[Clase interna ADEnvioCorreo:<br/>EnviarCorreo con parámetros SMTP]
    
    CallADEnvio --> EmailResult{Resultado<br/>== OK?}
    
    EmailResult -->|SÍ| LogSuccess[Log: Correo enviado exitosamente<br/>X registros notificados]
    LogSuccess --> EndSuccess
    
    EmailResult -->|NO| LogError[Log: Error al enviar correo<br/>Detalle del error]
    LogError --> EndError([Fin con error])
    
    CallSP -->|Excepción BD| CatchDBError[Catch: Error de conexión<br/>o ejecución de SP]
    CatchDBError --> LogDBError[Log: Error de base de datos]
    LogDBError --> EndError
    
    SendEmail -->|Excepción SMTP| CatchEmailError[Catch: Error de envío]
    CatchEmailError --> LogEmailError[Log: Error SMTP]
    LogEmailError --> EndError
    
    style Start fill:#4CAF50,color:#fff
    style EndSuccess fill:#4CAF50,color:#fff
    style EndError fill:#f44336,color:#fff
    style HasRecords fill:#2196F3,color:#fff
    style EmailResult fill:#2196F3,color:#fff
    style QueryDB fill:#9C27B0,color:#fff
```

## Componentes del Sistema

```mermaid
graph LR
    subgraph "SQL Server"
        Job[SQL Agent Job<br/>job_abst_AlertasSiembrasCaducar]
        SP[sp_ObtenerSiembrasPorCaducar]
        Tables[(Tablas:<br/>tbl_SiembraInventario_det<br/>tbl_articulos<br/>tbl_niveles<br/>SI_Articulo_Complemento<br/>SI_Responsable_Articulo<br/>Oficina)]
        
        Job -->|Ejecuta| App
        App -->|Llama| SP
        SP -->|Consulta| Tables
    end
    
    subgraph "Aplicación .NET 8"
        App[Program.cs<br/>Punto de entrada]
        Config[appsettings.json<br/>Configuración]
        
        App -->|Lee| Config
        App -->|Instancia| Service
        
        Service[SiembraNotificationService<br/>Lógica de negocio]
        Service -->|Usa| Interface[IEmailSender<br/>Abstracción]
        
        Interface -->|Implementa| Adapter[ADEnvioCorreoAdapter<br/>Adaptador]
        Adapter -->|Envuelve| ADClass[ADEnvioCorreo<br/>Clase interna Farmaenlace]
    end
    
    subgraph "Servidor SMTP"
        SMTP[Servidor SMTP<br/>Farmaenlace]
        ADClass -->|Envía| SMTP
    end
    
    subgraph "Destinatarios"
        Email[📧 Correos configurados<br/>Área responsable]
        SMTP -->|Entrega| Email
    end
    
    style Job fill:#FF9800,color:#fff
    style SP fill:#FF9800,color:#fff
    style Tables fill:#9C27B0,color:#fff
    style Service fill:#2196F3,color:#fff
    style Interface fill:#4CAF50,color:#fff
    style Adapter fill:#4CAF50,color:#fff
    style Config fill:#607D8B,color:#fff
```

## Arquitectura SOLID

```mermaid
classDiagram
    class IEmailSender {
        <<interface>>
        +SendAsync(string to, string subject, string htmlBody) Task~bool~
    }
    
    class ADEnvioCorreoAdapter {
        -IConfiguration _configuration
        +SendAsync(string to, string subject, string htmlBody) Task~bool~
        -ADEnvioCorreo _correo
    }
    
    class SiembraNotificationService {
        -IEmailSender _emailSender
        -IConfiguration _configuration
        +SiembraNotificationService(IEmailSender, IConfiguration)
        +ProcessNotificationsAsync() Task
        -BuildHtmlTable(DataTable data) string
    }
    
    class ADEnvioCorreo {
        <<external>>
        +servidorcorreos string
        +ClaveCorreo string
        +UsuarioCorreo string
        +EnviarCorreo(...) string
    }
    
    class Program {
        +Main(args) void
    }
    
    IEmailSender <|.. ADEnvioCorreoAdapter : implements
    ADEnvioCorreoAdapter --> ADEnvioCorreo : wraps
    SiembraNotificationService --> IEmailSender : depends on
    Program --> SiembraNotificationService : creates
```

---

## Semáforo de Colores - Lógica de Negocio

| Días Restantes | Color | Prioridad | CSS Style |
|----------------|-------|-----------|-----------|
| ≤ 5 días | 🔴 ROJO | CRÍTICO | `background-color:#ff4444;color:white` |
| 6-7 días | 🟡 AMARILLO | ADVERTENCIA | `background-color:#ffeb3b;color:black` |

---

**Autor**: Arquitectura Backend Farmaenlace  
**Proyecto**: Minimarket - Sistema de Alertas de Caducidad  
**Versión**: 1.0
