using System.ComponentModel.DataAnnotations;

namespace Server.Models.ModelAttributes
{
    public class EmailAttribute : RegularExpressionAttribute
    {
        public EmailAttribute() : base(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$")
        {
            ErrorMessage = "Invalid email format";
        }
    }
}