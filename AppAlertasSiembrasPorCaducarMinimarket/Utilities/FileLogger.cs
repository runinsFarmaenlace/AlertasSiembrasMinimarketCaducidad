namespace AppAlertasSiembrasPorCaducarMinimarket.Utilities
{
    /// <summary>
    /// Utilidad para escribir logs a archivo.
    /// Los logs se guardan en la carpeta Logs junto al ejecutable.
    /// Un archivo por día con formato: Log_YYYYMMDD.txt
    /// </summary>
    public static class FileLogger
    {
        private static readonly object _lock = new object();
        private static string? _logDirectory;

        /// <summary>
        /// Inicializa el directorio de logs.
        /// </summary>
        public static void Initialize()
        {
            try
            {
                // Crear carpeta Logs junto al ejecutable
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                _logDirectory = Path.Combine(appDirectory, "Logs");

                if (!Directory.Exists(_logDirectory))
                {
                    Directory.CreateDirectory(_logDirectory);
                }

                Console.WriteLine($"📁 Directorio de logs: {_logDirectory}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ No se pudo crear directorio de logs: {ex.Message}");
                _logDirectory = Path.GetTempPath(); // Fallback a carpeta temporal
            }
        }

        /// <summary>
        /// Escribe un mensaje de log con timestamp.
        /// </summary>
        public static void Log(string message, string level = "INFO")
        {
            if (string.IsNullOrEmpty(_logDirectory))
            {
                Initialize();
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string logMessage = $"[{timestamp}] [{level}] {message}";

            // Escribir en consola
            Console.WriteLine(message);

            // Escribir en archivo
            try
            {
                lock (_lock)
                {
                    string logFileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
                    string logFilePath = Path.Combine(_logDirectory!, logFileName);

                    File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                // Si falla el log a archivo, solo mostrar en consola
                Console.WriteLine($"⚠️ Error al escribir log: {ex.Message}");
            }
        }

        /// <summary>
        /// Log de información general.
        /// </summary>
        public static void Info(string message)
        {
            Log(message, "INFO");
        }

        /// <summary>
        /// Log de advertencia.
        /// </summary>
        public static void Warning(string message)
        {
            Log(message, "WARNING");
        }

        /// <summary>
        /// Log de error con excepción.
        /// </summary>
        public static void Error(string message, Exception? ex = null)
        {
            string fullMessage = message;
            if (ex != null)
            {
                fullMessage += $"\nExcepción: {ex.Message}\nStack Trace: {ex.StackTrace}";
            }
            Log(fullMessage, "ERROR");
        }

        /// <summary>
        /// Log de éxito.
        /// </summary>
        public static void Success(string message)
        {
            Log(message, "SUCCESS");
        }

        /// <summary>
        /// Retorna la ruta del archivo de log actual.
        /// </summary>
        public static string GetCurrentLogFilePath()
        {
            if (string.IsNullOrEmpty(_logDirectory))
            {
                Initialize();
            }
            string logFileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
            return Path.Combine(_logDirectory!, logFileName);
        }
    }
}
