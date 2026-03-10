using System.ComponentModel.DataAnnotations;

namespace YoussefWebApp.DTOs
{
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; } = string.Empty;
        [RegularExpression(
     @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
     ErrorMessage = "Password must contain upper, lower, number and special char")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
