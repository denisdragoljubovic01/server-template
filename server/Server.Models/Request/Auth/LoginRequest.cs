using Server.Models.ModelAttributes;
using System.ComponentModel.DataAnnotations;

namespace Server.Models.Request.Auth
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required."),
            Email,
             MaxLength(50, ErrorMessage = "Email cannot exceed 50 characters.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}