using Microsoft.AspNetCore.Identity;

namespace YoussefWebApp.Models
{
    public class AppUser  : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}

