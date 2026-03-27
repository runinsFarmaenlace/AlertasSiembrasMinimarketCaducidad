using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;
using System.Net;


    public class ADEnvioCorreo
    {

        public string servidorcorreos = "smtp-mail.outlook.com";

        public string UsuarioCorreo = "abastecimiento@farmaenlace.com";

        public string ClaveCorreo = "Yuqu3364";

        public string EnviarCorreo(string correoDE, string correoPARA, string CC, string Saludo, string Mensaje, string ruta_archivo)
        {
            if (UsuarioCorreo.Trim().Equals(""))
            {
                UsuarioCorreo = correoDE;
            }

            MailMessage mailMessage = new MailMessage(correoDE, correoPARA, Saludo, Mensaje);
            mailMessage.IsBodyHtml = true;
            Attachment attachment = null;
            try
            {
                if (!ruta_archivo.Equals(""))
                {
                    attachment = new Attachment(ruta_archivo, "application/octet-stream");
                    mailMessage.Attachments.Add(attachment);
                }

                if (!CC.Equals(""))
                {
                    string[] array = CC.Split(';');
                    for (int i = 0; i < array.Length; i++)
                    {
                        if (!array[i].Equals(""))
                        {
                            mailMessage.CC.Add(array[i]);
                        }
                    }
                }

                SmtpClient smtpClient;
                if (servidorcorreos == "")
                {
                    smtpClient = new SmtpClient("smtp-mail.outlook.com", 587);
                    smtpClient.Credentials = new NetworkCredential(UsuarioCorreo, ClaveCorreo);
                    smtpClient.Port = 587;
                    smtpClient.EnableSsl = true;
                }
                else
                {

                    //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                    // Para .NET Framework 4.0 o anterior
                    System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // 3072 = TLS 1.2
                    smtpClient = new SmtpClient(servidorcorreos);
                    smtpClient.Credentials = new NetworkCredential(UsuarioCorreo, ClaveCorreo);
                    smtpClient.EnableSsl = true;
                    smtpClient.Port = Convert.ToInt16(587);

                }

                try
                {
                    try
                    {
                        smtpClient.Send(mailMessage);
                    }
                    catch (Exception ex)
                    {

                    }

                    if (mailMessage.Attachments != null && mailMessage.Attachments.Count > 0)
                    {
                        mailMessage.Attachments.Clear();
                    }

                    mailMessage.Dispose();
                              

                // Usa:
                if (attachment != null)
                {
                    attachment.Dispose();
                }
                return "OK";
                }
                catch (SmtpFailedRecipientsException ex)
                {
                    mailMessage.Dispose();


                // Usa:
                if (attachment != null)
                {
                    attachment.Dispose();
                }
                return ex.Message;
                }
                catch (Exception ex2)
                {
                    mailMessage.Dispose();


                // Usa:
                if (attachment != null)
                {
                    attachment.Dispose();
                }
                return ex2.Message;
                }
            }
            catch (Exception ex3)
            {
                mailMessage.Dispose();


            // Usa:
            if (attachment != null)
            {
                attachment.Dispose();
            }
            return ex3.Message;
            }
        }

        public string EnviarCorreo(string correoDE, string correoPARA, string CC, string Saludo, string Mensaje, Stream stream_archivo, string nombreArchivo)
        {
            MailMessage mailMessage = new MailMessage(correoDE, correoPARA, Saludo, Mensaje);
            mailMessage.IsBodyHtml = true;
            Attachment attachment = null;
            try
            {
                if (stream_archivo != null)
                {
                    attachment = new Attachment(stream_archivo, nombreArchivo);
                    mailMessage.Attachments.Add(attachment);
                }

                if (!CC.Equals(""))
                {
                    string[] array = CC.Split(';');
                    for (int i = 0; i < array.Length; i++)
                    {
                        if (!array[i].Equals(""))
                        {
                            mailMessage.CC.Add(array[i]);
                        }
                    }
                }

                SmtpClient smtpClient = new SmtpClient(servidorcorreos);
                if (servidorcorreos == "")
                {
                    smtpClient = new SmtpClient("smtp-mail.outlook.com", 587);
                    smtpClient.Credentials = new NetworkCredential("farmaenlace_cia_ltda@outlook.com", "C0ntr@53n@");
                    smtpClient.Port = 587;
                    smtpClient.EnableSsl = true;
                }
                else
                {
                    smtpClient = new SmtpClient(servidorcorreos);
                    smtpClient.UseDefaultCredentials = true;
                }

                try
                {
                    smtpClient.Send(mailMessage);
                    if (mailMessage.Attachments != null && mailMessage.Attachments.Count > 0)
                    {
                        mailMessage.Attachments.Clear();
                    }

                    mailMessage.Dispose();


                // Usa:
                if (attachment != null)
                {
                    attachment.Dispose();
                }
                return "OK";
                }
                catch (SmtpFailedRecipientsException ex)
                {
                    mailMessage.Dispose();


                // Usa:
                if (attachment != null)
                {
                    attachment.Dispose();
                }
                return ex.Message;
                }
                catch (Exception ex2)
                {
                    mailMessage.Dispose();


                // Usa:
                if (attachment != null)
                {
                    attachment.Dispose();
                }
                return ex2.Message;
                }
            }
            catch (Exception ex3)
            {
                mailMessage.Dispose();


            // Usa:
            if (attachment != null)
            {
                attachment.Dispose();
            }
            return ex3.Message;
            }
        }

        public String EnviarCorreo(String correoDE, String correoPARA, String CC, String Saludo, String Mensaje, string ruta_archivo, string ruta_archivoTXT, string servermail)
        {
            try
            {
                System.Net.Mail.MailMessage mensaje = new System.Net.Mail.MailMessage(correoDE, correoPARA, Saludo, Mensaje);
                mensaje.IsBodyHtml = true;
                if (ruta_archivo.Trim() != "")
                {
                    Attachment data = new Attachment(ruta_archivo, MediaTypeNames.Application.Octet);
                    mensaje.Attachments.Add(data);
                }
                if (ruta_archivoTXT.Trim() != "")
                {
                    Attachment data1 = new Attachment(ruta_archivoTXT, MediaTypeNames.Application.Octet);
                    mensaje.Attachments.Add(data1);
                }


                if (!CC.Equals(""))
                {
                    string[] correos = CC.Split(';');
                    for (int i = 0; i < correos.Length; i++)
                    {
                        if (!correos[i].Equals(""))
                            mensaje.CC.Add(correos[i]);
                    }
                }
                System.Net.Mail.SmtpClient cliente = new System.Net.Mail.SmtpClient(servermail);
                cliente.UseDefaultCredentials = true;
                try
                {
                    cliente.Send(mensaje);
                    return "OK";
                }
                catch (System.Net.Mail.SmtpFailedRecipientsException ex)
                {
                    return ex.Message;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }

