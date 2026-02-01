using Server.Models.ModelAttributes;
using System.ComponentModel.DataAnnotations;

namespace Server.Models.Request.Auth
{
    public class SendResetTokenRequest
    {
        [Required(ErrorMessage = "Email is required."),
             MaxLength(50, ErrorMessage = "Email cannot exceed 50 characters."),
            Email]
        public string Email { get; set; } = string.Empty;
    }
}