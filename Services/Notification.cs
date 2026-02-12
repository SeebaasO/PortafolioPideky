using Microsoft.Extensions.Options;
using PortafolioPideky.Model;
using PortafolioPideky.Services.IServices;
using PortafolioPideky.Templates;
using System.Net;
using System.Net.Mail;

namespace PortafolioPideky.Services
{
    public class Notification : INotification
    {
        private readonly ILogger<Notification> _logger;
        private readonly Settings _settings;

        public Notification(IConfiguration configuration, ILogger<Notification> logger, IOptionsSnapshot<Settings> settings)
        {
            _logger = logger;
            _settings = settings.Value;
        }

        public async Task<bool> NotificationDefault(string subject, string message, string emails)
        {
            TemplateEmail templateEmail = new TemplateEmail(message);

            var result = false;

            try
            {
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(_settings.Email, _settings.Password);

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(_settings.Email);

                foreach (var correo in emails.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mail.To.Add(correo);
                }

                mail.Subject = subject;
                mail.IsBodyHtml = true;
                mail.Body = templateEmail.Template.ToString();
                smtpClient.SendAsync(mail, "Token");

                result = true;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }

            return result;
        }
    }
}
