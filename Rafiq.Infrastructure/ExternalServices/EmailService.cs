using Microsoft.Extensions.Options;
using Rafiq.Application.Common.Interfaces;
using Rafiq.Application.Settings;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Rafiq.Infrastructure.ExternalServices
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(new MailAddress(toEmail));

                using var client = new SmtpClient(_emailSettings.SmtpHost, _emailSettings.SmtpPort)
                {
                    Credentials = new NetworkCredential(_emailSettings.SmtpUser, _emailSettings.SmtpPass),
                    EnableSsl = true
                };

                await client.SendMailAsync(mailMessage);
                
                Console.WriteLine($"[EMAIL SENT SUCCESSFULLY TO {toEmail}]");
            }
            catch (Exception ex)
            {
                // In production, log the exception
                Console.WriteLine($"[EMAIL SENDING FAILED TO {toEmail}]: {ex.Message}");
            }
        }
    }
}
