# PROMPTS DEL PROYECTO
# Sistema de Alertas de Siembras por Caducar - Minimarket Farmaenlace

Este documento contiene todos los prompts/comandos utilizados durante la construcción del proyecto, organizados por fase de desarrollo.

---

## FASE 1: ANÁLISIS Y CONTEXTO

### Prompt 1.1: Contexto inicial del proyecto
```
Actúa como arquitecto de software backend especializado en SQL Server y C#.

Voy a construir un sistema de notificación automática de siembras próximas a caducar 
para el proyecto de Minimarket de Farmaenlace.

[Contexto del negocio, stack tecnológico y principios SOLID descritos...]
```

### Prompt 1.2: Información de estructura de datos
```
Proporción de:
- Query SQL con tablas reales: abst.tbl_SiembraInventario_det, tbl_articulos, tbl_niveles, etc.
- Columnas: si_idSiembra, si_codigo, si_producto, si_fecha_fin, etc.
- Filtros: si_estado = 'A', rea_descripcion = 'CONSUMO', nivel2 in ('MINI MARKET','HOGAR')
- Rango de caducidad: 7 días
- Cadena de conexión: MinimarketConnection
- Políticas de BDD en archivo POLITICA_OBJETOS_BDD.md
```

---

## FASE 2: BASE DE DATOS

### Prompt 2.1: Creación del Stored Procedure
```
Crear Stored Procedure sp_ObtenerSiembrasPorCaducar siguiendo:
- Políticas de Farmaenlace en POLITICA_OBJETOS_BDD.md
- Nomenclatura: sp_ (procedimiento almacenado)
- Parámetro: @dias_anticipacion INT = 7
- Variables internas con prefijo @v_
- Comentarios descriptivos
- Query base proporcionado con los filtros de negocio
```

### Prompt 2.2: Script del SQL Server Agent Job
```
Crear SQL Agent Job para ejecución diaria a las 07:00:
- Nomenclatura según políticas: job_<esquema>_<NombreDescriptivo>
- Paso (Step): pas_<nombre>_01
- Programación (Schedule): pro_<nombre>_01
- Ejecuta el .exe compilado de la aplicación
- Configuración de alertas en caso de fallo
```

---

## FASE 3: ARQUITECTURA C# (SOLID)

### Prompt 3.1: Interfaz IEmailSender (Dependency Inversion)
```
Crear interfaz IEmailSender.cs con:
- Método: Task<bool> SendAsync(string to, string subject, string htmlBody)
- Abstracción para desacoplar lógica de negocio del proveedor de correo concreto
- Ubicación: carpeta Interfaces/
```

### Prompt 3.2: Adaptador ADEnvioCorreoAdapter (Adapter Pattern)
```
Crear ADEnvioCorreoAdapter.cs que:
- Implementa IEmailSender
- Encapsula la clase concreta ADEnvioCorreo de Farmaenlace
- Lee configuración SMTP desde appsettings.json:
  * SmtpServer
  * SmtpPassword
  * SmtpUser
  * EmailFrom
- Maneja múltiples destinatarios separados por coma
- Retorna true si resultado == "OK"
- Ubicación: carpeta Adapters/
```

### Prompt 3.3: Servicio SiembraNotificationService (Single Responsibility)
```
Crear SiembraNotificationService.cs con:
- Constructor que recibe IEmailSender (inyección de dependencias)
- Método ProcessNotificationsAsync():
  * Consulta SP sp_ObtenerSiembrasPorCaducar
  * Si hay registros: construye HTML y envía correo
  * Si no hay registros: log informativo
- Método privado BuildHtmlTable(DataTable data):
  * Genera tabla HTML con estilos inline
  * Semáforo de colores: rojo ≤ 5 días, amarillo 6-7 días
  * Columnas: Id, Farmacia, Código, Descripción, Fecha Caducidad, Nivel, Días Restantes
- Lee configuración: cadena de conexión, días de anticipación, destinatarios
- Ubicación: carpeta Services/
```

### Prompt 3.4: Configuración appsettings.json
```
Crear appsettings.json con:
- ConnectionStrings:MinimarketConnection
- EmailSettings:
  * SmtpServer
  * SmtpPassword
  * SmtpUser
  * EmailFrom
  * EmailTo (múltiples separados por coma)
- NotificationSettings:
  * DiasAnticipacion (configurable, por defecto 7)
```

### Prompt 3.5: Program.cs - Punto de entrada
```
Modificar Program.cs para:
- Configurar IConfiguration para leer appsettings.json
- Configurar IServiceCollection (DI Container)
- Registrar IEmailSender → ADEnvioCorreoAdapter (Scoped)
- Registrar SiembraNotificationService (Scoped)
- Ejecutar ProcessNotificationsAsync()
- Manejo de excepciones con logging a consola
- Código async/await (Main async)
```

### Prompt 3.6: Instalación de paquetes NuGet
```
Agregar paquetes necesarios:
- Microsoft.Extensions.Configuration
- Microsoft.Extensions.Configuration.Json
- Microsoft.Extensions.DependencyInjection
- System.Data.SqlClient (o Microsoft.Data.SqlClient)
```

---

## FASE 4: DIAGRAMA DE FLUJO

### Prompt 4.1: Diagrama Mermaid
```
Generar diagrama de flujo Mermaid que muestre:
- Inicio: SQL Agent Job ejecuta .exe a las 07:00
- SP consulta siembras con filtros de negocio
- Decision: ¿Hay registros?
  * Sí → BuildHtmlTable → ADEnvioCorreoAdapter.SendAsync → Log resultado
  * No → Log "Sin siembras por vencer"
- Fin
```

---

## FASE 5: VALIDACIÓN Y DESPLIEGUE

### Prompt 5.1: Validación de compilación
```
Ejecutar build del proyecto para verificar:
- No hay errores de compilación
- Todas las referencias están correctas
- appsettings.json se copia a directorio de salida
```

### Prompt 5.2: Instrucciones de despliegue
```
Crear README_DEPLOYMENT.md con:
- Prerrequisitos: SQL Server, .NET 8 Runtime
- Pasos de instalación del SP
- Configuración de appsettings.json en servidor
- Creación del SQL Agent Job
- Pruebas de ejecución manual
- Logs de monitoreo
```

---

## FASE 6: MEJORAS OPCIONALES (FUTURO)

### Prompt 6.1: Logging estructurado (opcional)
```
Agregar Serilog para logging estructurado:
- Logs a archivo rotativo diario
- Niveles: Information, Warning, Error
- Formato JSON para integración con monitores
```

### Prompt 6.2: Tests unitarios (opcional)
```
Crear proyecto de tests con xUnit:
- Mock de IEmailSender para probar SiembraNotificationService
- Test de BuildHtmlTable con datos de prueba
- Test de lógica de semáforo de colores
```

---

## NOTAS IMPORTANTES

- **ADEnvioCorreo**: Clase interna de Farmaenlace, no modificar su firma
- **Políticas de BDD**: Seguir estrictamente POLITICA_OBJETOS_BDD.md
- **SOLID**: Separación de responsabilidades, inyección de dependencias
- **Configuración**: Todo parametrizable desde appsettings.json
- **Días de anticipación**: Configurable (query original usa 7 días)

---

## ORDEN DE EJECUCIÓN DE PROMPTS

1. Leer POLITICA_OBJETOS_BDD.md ✅
2. Crear MD de prompts (este archivo) ✅
3. Crear diagrama Mermaid ⏭️
4. Crear SP según políticas ⏭️
5. Crear estructura de carpetas C# ⏭️
6. Crear IEmailSender ⏭️
7. Crear ADEnvioCorreoAdapter ⏭️
8. Crear SiembraNotificationService ⏭️
9. Crear appsettings.json ⏭️
10. Modificar Program.cs ⏭️
11. Instalar paquetes NuGet ⏭️
12. Crear script SQL Agent Job ⏭️
13. Build y validación ⏭️

---

**Generado**: Sistema de Alertas de Siembras - Farmaenlace Minimarket  
**Arquitectura**: .NET 8 + SQL Server + SOLID Principles  
**Fecha**: 2024
