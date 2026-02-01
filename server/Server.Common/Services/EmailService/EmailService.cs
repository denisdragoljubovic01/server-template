using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using Server.Common.Config;
using Server.Models.Request.Auth;

namespace Server.Common.Services.EmailService
{
    public class EmailService : IEmailService
    {
        public async Task SendMail(MailRequest request)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress("Template", ConfigProvider.MailFrom));
            email.To.Add(MailboxAddress.Parse(request.EmailTo));
            email.Subject = request.Subject;
            email.Body = new TextPart(TextFormat.Html) 
            { 
                Text = request.Body 
            };

            var smtp = new SmtpClient();

            smtp.Connect(ConfigProvider.MailHost, ConfigProvider.MailPort, false);
            smtp.Authenticate(ConfigProvider.MailFrom, ConfigProvider.MailPassword);

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
            smtp.Dispose();
        }
    }
}
