using Server.Models.ModelAttributes;
using System.ComponentModel.DataAnnotations;

namespace Server.Models.Request.User
{
    public class AddUserRequest
    {
        [Required(ErrorMessage = "First name is required."),
            MaxLength(25, ErrorMessage = "First name cannot exceed 25 characters.")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Last name is required."),
            MaxLength(25, ErrorMessage = "Last name cannot exceed 25 characters.")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email is required."),
            Email,
            MaxLength(50, ErrorMessage = "Email cannot exceed 50 characters."),]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Role is required."),
            Range(0, 4, ErrorMessage = "Role must be between 0 and 4.")]
        public short Role { get; set; }
    }
}