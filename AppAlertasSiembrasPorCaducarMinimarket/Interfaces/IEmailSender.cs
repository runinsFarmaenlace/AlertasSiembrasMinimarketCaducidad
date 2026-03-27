namespace AppAlertasSiembrasPorCaducarMinimarket.Interfaces
{
    /// <summary>
    /// Abstracción para el envío de correos electrónicos.
    /// Permite desacoplar la lógica de negocio del proveedor concreto de email.
    /// Principio SOLID: Dependency Inversion (depender de abstracciones).
    /// </summary>
    public interface IEmailSender
    {
        /// <summary>
        /// Envía un correo electrónico en formato HTML con archivo adjunto opcional.
        /// </summary>
        /// <param name="to">Destinatario(s) separados por coma</param>
        /// <param name="subject">Asunto del correo</param>
        /// <param name="htmlBody">Cuerpo del correo en formato HTML</param>
        /// <param name="attachmentPath">Ruta del archivo adjunto (opcional, puede ser vacío o null)</param>
        /// <returns>True si el envío fue exitoso, False en caso contrario</returns>
        Task<bool> SendAsync(string to, string subject, string htmlBody, string? attachmentPath = null);
    }
}
