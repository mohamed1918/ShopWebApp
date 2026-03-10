using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using YoussefWebApp.DTOs;
using YoussefWebApp.Models;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public AuthService(UserManager<AppUser> userManager, IConfiguration config, IEmailService emailService)
        {
            _userManager = userManager;
            _config = config;
            _emailService = emailService;
        }

        public async Task<string> RegisterAsync(RegisterDto model)
        {
            var user = new AppUser { UserName = model.UserName, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return string.Join(", ", result.Errors.Select(e => e.Description));

            // --- Welcome Email ---
            _ = Task.Run(async () =>
            {
                try
                {
                    string subject = "Welcome to YoussefStore!";
                    string body = $"<h1>Welcome {user.UserName}!</h1><p>Thanks for joining us. Start shopping now!</p>";
                    await _emailService.SendEmailAsync(user.Email!, subject, body);
                }
                catch { /* Log error silently */ }
            });

            return "Success";
        }

        public async Task<string> LoginAsync(LoginDto model)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return "Invalid credentials";

            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(AppUser user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<bool> AssignRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            // التأكد إن الـ Role موجودة أصلاً في السيستم
            // ملاحظة: لو بتستخدم RoleManager تقدر تتأكد هنا، بس Identity هيرجع Error لو مش موجودة
            var result = await _userManager.AddToRoleAsync(user, roleName);

            return result.Succeeded;
        }
        public async Task<string> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return "User not found";

            // توليد توكن إعادة تعيين كلمة السر
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // في الحقيقة بتبعت لينك للـ Frontend شايل التوكن ده
            var resetLink = $"https://youssefstore.com/reset-password?email={email}&token={Uri.EscapeDataString(token)}";

            await _emailService.SendEmailAsync(user.Email!, "Reset Your Password",
                $"<p>Click <a href='{resetLink}'>here</a> to reset your password.</p>");

            return "Success";
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) return false;

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            return result.Succeeded;
        }
        public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            return result.Succeeded;
        }
    }
}