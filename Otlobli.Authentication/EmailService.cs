using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;

namespace Otlobli.Authentication
{
    public class EmailService : IIdentityMessageService
    {
        public async Task SendAsync(IdentityMessage message)
        {
            await configSendGridasync(message);
        }

        // Use NuGet to install SendGrid (Basic C# client lib) 
        private async Task configSendGridasync(IdentityMessage identityMessage)
        {
            try
            {
                SmtpClient emailClient = new SmtpClient();

                string senderAccount = "noreply@otloblee.com";

                emailClient.Host = "smtpout.asia.secureserver.net";
                emailClient.Port = 3535;
                emailClient.EnableSsl = false;
                emailClient.Timeout = 80000;

                emailClient.UseDefaultCredentials = false;
                string smtpUserName = "noreply@otloblee.net";
                string smtpPassword = "REDACTED";
                emailClient.Credentials = new NetworkCredential(smtpUserName, smtpPassword);

                MailMessage message = new MailMessage
                {
                    From = new MailAddress(senderAccount),
                    Body = identityMessage.Body,
                    IsBodyHtml = true,
                    Subject = identityMessage.Subject
                };

                message.To.Add(identityMessage.Destination);
                emailClient.Send(message);
            }
            catch (Exception ex)
            {
            }
            await Task.FromResult(0);
        }
    }
}