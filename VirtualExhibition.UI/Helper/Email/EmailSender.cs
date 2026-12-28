using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI.Helper.Email
{
    public class EmailSender : IEmailSender
    {
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        public EmailSender(
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _settings = settings;
            _environment = environment;
        }

        public async Task SendEmailAsync(string to, string subject, string message)
        {
            var emailInformation = _settings.Value.EmailInformation;

            using (var client = new SmtpClient())
            {
                var Credential = new NetworkCredential
                {
                    UserName = emailInformation.EmailAddress,
                    Password = emailInformation.EmailPassword,
                };
                client.UseDefaultCredentials = false;
                client.Credentials = Credential;
                client.Host = emailInformation.Host;
                client.Port = emailInformation.Port;
                client.EnableSsl = false;

                using (var emailMessage = new MailMessage())
                {
                    emailMessage.To.Add(new MailAddress(to));
                    emailMessage.From = new MailAddress(emailInformation.EmailAddress, "نمایشگاه مجازی استان کردستان");
                    emailMessage.Subject = subject;
                    emailMessage.IsBodyHtml = true;
                    emailMessage.Body = message;
                    client.Send(emailMessage);
                };
            }

            await Task.CompletedTask;
        }
    }
}