using System.ComponentModel.DataAnnotations;

namespace Server.Models.Request.Auth
{
    public class ResetPasswordRequest
    {
        [Required]
        public Guid Token { get; set; } = Guid.Empty;
        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}