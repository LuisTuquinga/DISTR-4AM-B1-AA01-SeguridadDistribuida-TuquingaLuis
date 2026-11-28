using System.Net;
using System.Net.Mail;

namespace Notificaciones.Api.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task<bool> EnviarAsync(string destinatario, string nombre, string asunto, string cuerpo)
        {
            try
            {
                var smtpHost = _config["Smtp:Host"]!;
                var smtpPort = int.Parse(_config["Smtp:Port"]!);
                var smtpUser = _config["Smtp:Usuario"]!;
                var smtpPass = _config["Smtp:Password"]!;

                using var cliente = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUser, smtpPass)
                };

                var mensaje = new MailMessage
                {
                    From = new MailAddress(smtpUser, "Sistema de Autenticacion"),
                    Subject = asunto,
                    Body = cuerpo,
                    IsBodyHtml = false
                };
                mensaje.To.Add(new MailAddress(destinatario, nombre));

                await cliente.SendMailAsync(mensaje);
                _logger.LogInformation("Correo enviado a {Destinatario}", destinatario);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al enviar correo a {Destinatario}: {Error}", destinatario, ex.Message);
                return false;
            }
        }
    }
}
