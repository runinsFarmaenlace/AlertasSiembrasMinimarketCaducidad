using AppAlertasSiembrasPorCaducarMinimarket.Adapters;
using AppAlertasSiembrasPorCaducarMinimarket.Interfaces;
using AppAlertasSiembrasPorCaducarMinimarket.Services;
using AppAlertasSiembrasPorCaducarMinimarket.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppAlertasSiembrasPorCaducarMinimarket
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Inicializar sistema de logging
            FileLogger.Initialize();

            FileLogger.Info("═══════════════════════════════════════════════════════════");
            FileLogger.Info("   Sistema de Alertas de Siembras por Caducar");
            FileLogger.Info("   Minimarket Farmaenlace");
            FileLogger.Info("═══════════════════════════════════════════════════════════");
            FileLogger.Info($"📁 Logs guardados en: {FileLogger.GetCurrentLogFilePath()}");
            FileLogger.Info("");

            try
            {
                FileLogger.Info("⚙️ Configurando aplicación...");

                // Usar directorio del ejecutable, NO Directory.GetCurrentDirectory() que puede ser C:\Windows\system32
                string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string appSettingsPath = Path.Combine(exeDirectory, "appsettings.json");

                FileLogger.Info($"📂 Directorio del ejecutable: {exeDirectory}");
                FileLogger.Info($"📄 Buscando appsettings.json en: {appSettingsPath}");

                if (!File.Exists(appSettingsPath))
                {
                    FileLogger.Error($"❌ ERROR: No se encontró el archivo appsettings.json en: {appSettingsPath}");
                    throw new FileNotFoundException($"Archivo appsettings.json no encontrado en: {appSettingsPath}");
                }

                FileLogger.Info($"✅ Archivo de configuración encontrado");

                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(exeDirectory)  // Usar directorio del exe
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                FileLogger.Info("✅ Configuración cargada correctamente");

                // Configurar Dependency Injection Container
                FileLogger.Info("⚙️ Configurando Dependency Injection...");

                var serviceProvider = new ServiceCollection()
                    .AddSingleton<IConfiguration>(configuration)
                    .AddScoped<IEmailSender, ADEnvioCorreoAdapter>()
                    .AddScoped<SiembraNotificationService>()
                    .BuildServiceProvider();

                FileLogger.Info("✅ Contenedor DI configurado");

                // Obtener instancia del servicio y ejecutar proceso
                FileLogger.Info("🚀 Iniciando proceso de notificaciones...");

                using (var scope = serviceProvider.CreateScope())
                {
                    var notificationService = scope.ServiceProvider.GetRequiredService<SiembraNotificationService>();
                    await notificationService.ProcessNotificationsAsync();
                }

                FileLogger.Success("");
                FileLogger.Success("═══════════════════════════════════════════════════════════");
                FileLogger.Success("   ✅ Proceso finalizado exitosamente");
                FileLogger.Success("═══════════════════════════════════════════════════════════");

                // Esperar tecla solo si es ejecución manual (no Task Scheduler/Job)
                if (Environment.UserInteractive && IsRunningInConsole())
                {
                    Console.WriteLine();
                    Console.WriteLine("Presione cualquier tecla para cerrar...");
                    Console.ReadKey();
                }

                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                FileLogger.Error("");
                FileLogger.Error("═══════════════════════════════════════════════════════════");
                FileLogger.Error("❌ ERROR CRÍTICO EN LA APLICACIÓN");
                FileLogger.Error("═══════════════════════════════════════════════════════════");
                FileLogger.Error($"Tipo de error: {ex.GetType().Name}");
                FileLogger.Error($"Mensaje: {ex.Message}");
                FileLogger.Error($"Stack Trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    FileLogger.Error($"Inner Exception: {ex.InnerException.Message}");
                }

                FileLogger.Error("═══════════════════════════════════════════════════════════");
                FileLogger.Error($"📁 Revisar log completo en: {FileLogger.GetCurrentLogFilePath()}");

                // Esperar tecla solo si es ejecución manual
                if (Environment.UserInteractive && IsRunningInConsole())
                {
                    Console.WriteLine();
                    Console.WriteLine("Presione cualquier tecla para cerrar...");
                    Console.ReadKey();
                }

                Environment.Exit(1);
            }
        }

        /// <summary>
        /// Detecta si la aplicación se está ejecutando en una consola real.
        /// </summary>
        private static bool IsRunningInConsole()
        {
            try
            {
                // Si podemos obtener el tamaño de la ventana, es una consola real
                _ = Console.WindowHeight;
                return true;
            }
            catch
            {
                // Si falla, se está ejecutando sin consola (Task Scheduler sin ventana)
                return false;
            }
        }
    }
}
