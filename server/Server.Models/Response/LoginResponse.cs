namespace Server.Models.Response
{
    public class LoginResponse
    {
        public long Id { get; set; }
        public string Token { get; set; } = string.Empty;
    }
}