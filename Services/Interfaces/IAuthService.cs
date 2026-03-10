using System.Threading.Tasks;
using YoussefWebApp.DTOs;

namespace YoussefWebApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto model);
        Task<string> LoginAsync(LoginDto model);
        Task<bool> AssignRoleAsync(string userId, string roleName);
        Task<string> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(ResetPasswordDto model);
        Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    }
}
