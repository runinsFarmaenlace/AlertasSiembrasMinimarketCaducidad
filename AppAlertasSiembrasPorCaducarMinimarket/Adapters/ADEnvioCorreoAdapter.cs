using AppAlertasSiembrasPorCaducarMinimarket.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AppAlertasSiembrasPorCaducarMinimarket.Adapters
{
    /// <summary>
    /// Adaptador que envuelve la clase ADEnvioCorreo de Farmaenlace.
    /// Implementa IEmailSender para cumplir con Dependency Inversion Principle.
    /// Lee configuración SMTP desde appsettings.json.
    /// </summary>
    public class ADEnvioCorreoAdapter : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public ADEnvioCorreoAdapter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Envía correo usando ADEnvioCorreo con la firma exacta de Farmaenlace.
        /// Firma del método real: EnviarCorreo(correoDE, correoPARA, CC, Saludo, Mensaje, ruta_archivo)
        /// </summary>
        public async Task<bool> SendAsync(string to, string subject, string htmlBody, string? attachmentPath = null)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Instanciar clase real de Farmaenlace
                    ADEnvioCorreo correo = new ADEnvioCorreo();

                    // Configurar SMTP desde appsettings.json (sobrescribir valores por defecto)
                    string smtpServer = _configuration["EmailSettings:SmtpServer"];
                    if (!string.IsNullOrEmpty(smtpServer))
                    {
                        correo.servidorcorreos = smtpServer;
                    }

                    string smtpPassword = _configuration["EmailSettings:SmtpPassword"];
                    if (!string.IsNullOrEmpty(smtpPassword))
                    {
                        correo.ClaveCorreo = smtpPassword;
                    }

                    string smtpUser = _configuration["EmailSettings:SmtpUser"];
                    if (!string.IsNullOrEmpty(smtpUser))
                    {
                        correo.UsuarioCorreo = smtpUser;
                    }

                    string remitente = _configuration["EmailSettings:EmailFrom"] 
                        ?? correo.UsuarioCorreo;

                    // Enviar correo con firma real de ADEnvioCorreo de Farmaenlace
                    // Parámetros: (correoDE, correoPARA, CC, Saludo, Mensaje, ruta_archivo)
                    string resultado = correo.EnviarCorreo(
                        remitente,                          // correoDE
                        to,                                 // correoPARA (múltiples separados por coma)
                        "",                                 // CC (vacío, separar por punto y coma si necesario)
                        subject,                            // Saludo (subject del correo)
                        htmlBody,                           // Mensaje (body HTML)
                        attachmentPath ?? ""                // ruta_archivo (Excel adjunto o vacío)
                    );

                    // Evaluar resultado según lógica de Farmaenlace
                    if (resultado.Equals("OK", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"✅ Correo enviado exitosamente a: {to}");
                        if (!string.IsNullOrEmpty(attachmentPath))
                        {
                            Console.WriteLine($"📎 Archivo adjunto: {Path.GetFileName(attachmentPath)}");
                        }
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"❌ Error al enviar correo: {resultado}");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Excepción en ADEnvioCorreoAdapter: {ex.Message}");
                    return false;
                }
            });
        }
    }
}
