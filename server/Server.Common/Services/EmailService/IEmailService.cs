using Server.Models.Request.Auth;

namespace Server.Common.Services.EmailService
{
    public interface IEmailService
    {
        Task SendMail(MailRequest request);
    }
}