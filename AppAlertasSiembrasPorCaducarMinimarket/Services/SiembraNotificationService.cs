using AppAlertasSiembrasPorCaducarMinimarket.Interfaces;
using AppAlertasSiembrasPorCaducarMinimarket.Utilities;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace AppAlertasSiembrasPorCaducarMinimarket.Services
{
    /// <summary>
    /// Servicio de notificaciones de siembras próximas a caducar.
    /// Principio SOLID: Single Responsibility - solo orquesta el proceso de notificación.
    /// Recibe IEmailSender por constructor (Dependency Inversion).
    /// </summary>
    public class SiembraNotificationService
    {
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;

        public SiembraNotificationService(IEmailSender emailSender, IConfiguration configuration)
        {
            _emailSender = emailSender;
            _configuration = configuration;

            // Configurar licencia EPPlus (no comercial o con licencia)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        /// <summary>
        /// Proceso principal: consulta siembras y envía notificación si hay registros.
        /// </summary>
        public async Task ProcessNotificationsAsync()
        {
            Console.WriteLine("🚀 Iniciando proceso de notificación de siembras...");
            Console.WriteLine($"📅 Fecha de ejecución: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            string? archivoExcel = null;

            try
            {
                // Leer configuración
                string connectionString = _configuration.GetConnectionString("MinimarketConnection")
                    ?? throw new InvalidOperationException("ConnectionString 'MinimarketConnection' no configurada");

                int diasAnticipacion = int.Parse(_configuration["NotificationSettings:DiasAnticipacion"] ?? "7");
                string destinatarios = _configuration["EmailSettings:EmailTo"]
                    ?? throw new InvalidOperationException("EmailTo no configurado");

                Console.WriteLine($"⚙️ Días de anticipación: {diasAnticipacion}");
                Console.WriteLine($"📧 Destinatarios: {destinatarios}");

                // Consultar siembras desde SP
                DataTable siembras = await ConsultarSiembrasPorCaducarAsync(connectionString, diasAnticipacion);

                if (siembras.Rows.Count == 0)
                {
                    Console.WriteLine($"ℹ️ No se encontraron siembras próximas a caducar en los próximos {diasAnticipacion} días.");
                    return;
                }

                Console.WriteLine($"⚠️ Se encontraron {siembras.Rows.Count} siembra(s) próxima(s) a caducar.");

                // Generar archivo Excel
                archivoExcel = BuildExcelFile(siembras);
                Console.WriteLine($"📊 Archivo Excel generado: {archivoExcel}");

                // Construir cuerpo del correo simple
                string htmlBody = BuildEmailBody(siembras.Rows.Count, diasAnticipacion);

                // Enviar correo con Excel adjunto
                string subject = $"⚠️ ALERTA: {siembras.Rows.Count} Siembras próximas a caducar - Minimarket Farmaenlace";

                bool enviado = await _emailSender.SendAsync(destinatarios, subject, htmlBody, archivoExcel);

                if (enviado)
                {
                    Console.WriteLine($"✅ Proceso completado exitosamente. {siembras.Rows.Count} registros notificados.");
                }
                else
                {
                    Console.WriteLine("❌ El correo no pudo ser enviado. Revisar logs de ADEnvioCorreo.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en ProcessNotificationsAsync: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                // Limpiar archivo temporal
                if (!string.IsNullOrEmpty(archivoExcel) && File.Exists(archivoExcel))
                {
                    try
                    {
                        File.Delete(archivoExcel);
                        Console.WriteLine($"🗑️ Archivo temporal eliminado: {archivoExcel}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ No se pudo eliminar archivo temporal: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// Ejecuta el SP sp_ObtenerSiembrasPorCaducar y retorna DataTable.
        /// </summary>
        private async Task<DataTable> ConsultarSiembrasPorCaducarAsync(string connectionString, int diasAnticipacion)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand("[abst].[pa_ObtenerSiembrasPorCaducar]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 60;
                        command.Parameters.AddWithValue("@dias_anticipacion", diasAnticipacion);

                        FileLogger.Info($"Abriendo conexión a base de datos...");
                        await connection.OpenAsync();
                        FileLogger.Info("Conexión abierta exitosamente. Ejecutando procedimiento almacenado...");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }

                        FileLogger.Info($"Procedimiento ejecutado. {dataTable.Rows.Count} filas obtenidas.");
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                FileLogger.Error($"Error SQL al consultar siembras: {sqlEx.Message}");
                FileLogger.Error($"SQL Error Number: {sqlEx.Number}");
                FileLogger.Error($"SQL Error State: {sqlEx.State}");
                throw;
            }
            catch (Exception ex)
            {
                FileLogger.Error($"Error general al consultar siembras: {ex.Message}");
                throw;
            }

            return dataTable;
        }

        /// <summary>
        /// Genera archivo Excel con formato profesional y semáforo de colores.
        /// Principio DRY: único método para generar Excel.
        /// </summary>
        private string BuildExcelFile(DataTable data)
        {
            string fileName = $"Siembras_Caducar_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string tempPath = Path.Combine(Path.GetTempPath(), fileName);

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Siembras por Caducar");

                // Título del reporte
                worksheet.Cells["A1:G1"].Merge = true;
                worksheet.Cells["A1"].Value = "⚠️ REPORTE DE SIEMBRAS PRÓXIMAS A CADUCAR";
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(25, 118, 210));
                worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.White);
                worksheet.Row(1).Height = 30;

                // Información del reporte
                worksheet.Cells["A2"].Value = $"Fecha del reporte: {DateTime.Now:dd/MM/yyyy HH:mm}";
                worksheet.Cells["A2"].Style.Font.Italic = true;
                worksheet.Cells["A3"].Value = $"Total de registros: {data.Rows.Count}";
                worksheet.Cells["A3"].Style.Font.Bold = true;

                // Encabezados de columnas (fila 5)
                int headerRow = 5;
                string[] headers = { "ID Farmacia", "Farmacia", "Código", "Descripción", "Fecha Caducidad", "Nivel", "Días Restantes" };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cells[headerRow, i + 1];
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(33, 150, 243));
                    cell.Style.Font.Color.SetColor(Color.White);
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }
                worksheet.Row(headerRow).Height = 25;

                // Datos (empezando en fila 6)
                int currentRow = headerRow + 1;
                foreach (DataRow row in data.Rows)
                {
                    worksheet.Cells[currentRow, 1].Value = row["Id"].ToString();  // String para preservar ceros iniciales
                    worksheet.Cells[currentRow, 2].Value = row["Farmacia"].ToString();
                    worksheet.Cells[currentRow, 3].Value = row["Codigo"].ToString();
                    worksheet.Cells[currentRow, 4].Value = row["Descripcion"].ToString();
                    worksheet.Cells[currentRow, 5].Value = Convert.ToDateTime(row["FechaCaducidad"]);
                    worksheet.Cells[currentRow, 5].Style.Numberformat.Format = "dd/mm/yyyy";
                    worksheet.Cells[currentRow, 6].Value = row["Nivel"].ToString();

                    int diasRestantes = Convert.ToInt32(row["DiasRestantes"]);
                    worksheet.Cells[currentRow, 7].Value = diasRestantes;

                    // Aplicar semáforo de colores a columna "Días Restantes"
                    var cellDias = worksheet.Cells[currentRow, 7];
                    cellDias.Style.Font.Bold = true;
                    cellDias.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    if (diasRestantes <= 5)
                    {
                        // ROJO - Crítico
                        cellDias.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellDias.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 68, 68));
                        cellDias.Style.Font.Color.SetColor(Color.White);
                    }
                    else if (diasRestantes <= 7)
                    {
                        // AMARILLO - Advertencia
                        cellDias.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        cellDias.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 59));
                        cellDias.Style.Font.Color.SetColor(Color.Black);
                    }

                    // Bordes a todas las celdas
                    for (int col = 1; col <= 7; col++)
                    {
                        worksheet.Cells[currentRow, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }

                    currentRow++;
                }

                // Leyenda de colores
                int legendRow = currentRow + 2;
                worksheet.Cells[legendRow, 1].Value = "Leyenda:";
                worksheet.Cells[legendRow, 1].Style.Font.Bold = true;

                worksheet.Cells[legendRow + 1, 1].Value = "🔴 CRÍTICO";
                worksheet.Cells[legendRow + 1, 2].Value = "≤ 5 días";
                worksheet.Cells[legendRow + 1, 1, legendRow + 1, 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[legendRow + 1, 1, legendRow + 1, 2].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 68, 68));
                worksheet.Cells[legendRow + 1, 1, legendRow + 1, 2].Style.Font.Color.SetColor(Color.White);
                worksheet.Cells[legendRow + 1, 1, legendRow + 1, 2].Style.Font.Bold = true;

                worksheet.Cells[legendRow + 2, 1].Value = "🟡 ADVERTENCIA";
                worksheet.Cells[legendRow + 2, 2].Value = "6-7 días";
                worksheet.Cells[legendRow + 2, 1, legendRow + 2, 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[legendRow + 2, 1, legendRow + 2, 2].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 59));
                worksheet.Cells[legendRow + 2, 1, legendRow + 2, 2].Style.Font.Bold = true;

                // Ajustar ancho de columnas
                worksheet.Column(1).Width = 15;  // ID Farmacia (string)
                worksheet.Column(2).Width = 30;  // Farmacia
                worksheet.Column(3).Width = 15;  // Código
                worksheet.Column(4).Width = 50;  // Descripción
                worksheet.Column(5).Width = 18;  // Fecha Caducidad
                worksheet.Column(6).Width = 20;  // Nivel
                worksheet.Column(7).Width = 18;  // Días Restantes

                // Aplicar filtros automáticos
                worksheet.Cells[headerRow, 1, currentRow - 1, 7].AutoFilter = true;

                // Congelar paneles (encabezado fijo)
                worksheet.View.FreezePanes(headerRow + 1, 1);

                // Guardar archivo
                FileInfo fileInfo = new FileInfo(tempPath);
                package.SaveAs(fileInfo);
            }

            return tempPath;
        }

        /// <summary>
        /// Construye el cuerpo HTML simple del correo con resumen.
        /// El detalle va en el Excel adjunto.
        /// </summary>
        private string BuildEmailBody(int totalRegistros, int diasAnticipacion)
        {
            StringBuilder html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset='UTF-8'>");
            html.AppendLine("    <style>");
            html.AppendLine("        body { font-family: Arial, sans-serif; margin: 20px; color: #333; }");
            html.AppendLine("        .header { background-color: #d32f2f; color: white; padding: 20px; border-radius: 5px; }");
            html.AppendLine("        .content { margin-top: 20px; line-height: 1.6; }");
            html.AppendLine("        .highlight { background-color: #ffeb3b; padding: 2px 6px; font-weight: bold; }");
            html.AppendLine("        .footer { margin-top: 30px; font-size: 12px; color: #666; border-top: 1px solid #ddd; padding-top: 10px; }");
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("    <div class='header'>");
            html.AppendLine("        <h2>⚠️ ALERTA: Siembras de Minimarket Próximas a Caducar</h2>");
            html.AppendLine("    </div>");
            html.AppendLine("    <div class='content'>");
            html.AppendLine("        <p>Estimado equipo,</p>");
            html.AppendLine($"        <p>Se han detectado <span class='highlight'>{totalRegistros} siembra(s)</span> que caducarán en los próximos {diasAnticipacion} días y requieren atención inmediata.</p>");
            html.AppendLine("        <p><strong>📎 Por favor revise el archivo Excel adjunto</strong> con el detalle completo de:</p>");
            html.AppendLine("        <ul>");
            html.AppendLine("            <li>ID de farmacia (preserva ceros iniciales)</li>");
            html.AppendLine("            <li>Nombre de la farmacia</li>");
            html.AppendLine("            <li>Código y descripción del producto</li>");
            html.AppendLine("            <li>Fecha de caducidad</li>");
            html.AppendLine("            <li>Días restantes (con código de colores)</li>");
            html.AppendLine("        </ul>");
            html.AppendLine("        <p><strong>Código de colores en el Excel:</strong></p>");
            html.AppendLine("        <ul>");
            html.AppendLine("            <li>🔴 <strong>ROJO (CRÍTICO):</strong> 5 días o menos hasta la caducidad</li>");
            html.AppendLine("            <li>🟡 <strong>AMARILLO (ADVERTENCIA):</strong> 6 a 7 días hasta la caducidad</li>");
            html.AppendLine("        </ul>");
            html.AppendLine($"        <p>Fecha de generación del reporte: <strong>{DateTime.Now:dd/MM/yyyy HH:mm}</strong></p>");
            html.AppendLine("    </div>");
            html.AppendLine("    <div class='footer'>");
            html.AppendLine("        <p>Este es un correo automático generado por el sistema de alertas de Minimarket Farmaenlace.</p>");
            html.AppendLine("        <p><em>No responder a este correo.</em></p>");
            html.AppendLine("    </div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            return html.ToString();
        }
    }
}
