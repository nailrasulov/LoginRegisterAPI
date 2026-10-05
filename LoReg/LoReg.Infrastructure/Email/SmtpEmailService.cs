using LoReg.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Infrastructure.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly ILogger<SmtpEmailService> _logger;
        private readonly SmtpSettings _smtpSettings;

        public SmtpEmailService(ILogger<SmtpEmailService> logger, IOptions<SmtpSettings> smtpSettings)
        {
            _logger = logger;
            _smtpSettings = smtpSettings.Value;
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink)
        {
            try
            {
                using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                    EnableSsl = true
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
                    Subject = "Şifrə sıfırlama linki",
                    Body = BuildEmailBody(fullName, resetLink),
                    IsBodyHtml = true
                };

                message.To.Add(toEmail);

                await client.SendMailAsync(message);

                _logger.LogInformation("Şifrə sıfırlama email-i göndərildi: {Email}", toEmail);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email göndərilə bilmədi: {Email}", toEmail);
                throw;
            }
        }

        public async Task SendEmailConfirmationAsync(string toEmail, string fullName, string confirmationLink)
        {
            try
            {
                using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                    EnableSsl = true
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
                    Subject = "Email ünvanınızı təsdiqləyin",
                    Body = BuildConfirmationEmailBody(fullName, confirmationLink),
                    IsBodyHtml = true
                };
                message.To.Add(toEmail);

                await client.SendMailAsync(message);
                _logger.LogInformation("Email confirmation göndərildi: {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email confirmation göndərilə bilmədi: {Email}", toEmail);
                throw;
            }
        }

        private static string BuildConfirmationEmailBody(string fullName, string confirmationLink)
        {
            return $@"
        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
            <h2 style='color: #4F46E5;'>Salam, {fullName}</h2>
            <p>Diabetes Management System-ə xoş gəldiniz! Qeydiyyatı tamamlamaq üçün email ünvanınızı təsdiqləyin:</p>
            <a href='{confirmationLink}' 
               style='display: inline-block; padding: 12px 24px; background-color: #4F46E5; 
                      color: white; text-decoration: none; border-radius: 8px; margin: 16px 0;'>
                Email-i təsdiqlə
            </a>
            <p style='color: #666; font-size: 14px;'>
                Bu link <strong>24 saat</strong> ərzində aktivdir.
            </p>
            <p style='color: #666; font-size: 14px;'>
                Əgər bu qeydiyyatı siz etməmisinizsə, bu email-i nəzərə almayın.
            </p>
        </div>";
        }

        private static string BuildEmailBody(string fullName, string resetLink)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                <h2 style='color: #4F46E5;'>Salam, {fullName}</h2>
                <p>Şifrənizi sıfırlamaq üçün tələb göndərdiniz.</p>
                <p>Aşağıdakı düyməyə klikləyərək yeni şifrə təyin edə bilərsiniz:</p>
                <a href='{resetLink}' 
                   style='display: inline-block; padding: 12px 24px; background-color: #4F46E5; 
                          color: white; text-decoration: none; border-radius: 8px; margin: 16px 0;'>
                    Şifrəni sıfırla
                </a>
                <p style='color: #666; font-size: 14px;'>
                    Bu link <strong>15 dəqiqə</strong> ərzində aktivdir.
                </p>
                <p style='color: #666; font-size: 14px;'>
                    Əgər bu tələbi siz göndərməmisinizsə, bu email-i nəzərə almayın — 
                    hesabınızda heç bir dəyişiklik edilməyəcək.
                </p>
            </div>";
        } 
    }
}
