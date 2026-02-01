namespace Server.Models.Request.Auth
{
    public class MailRequest
    {
        public string EmailTo { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}