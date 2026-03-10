using Microsoft.AspNetCore.Authorization; // مهم جداً عشان الـ Authorize
using Microsoft.AspNetCore.Mvc;
using YoussefWebApp.DTOs;
using YoussefWebApp.Models;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            var result = await _authService.RegisterAsync(model);

            if (result == "Success")
                return Ok(new { Message = "User registered successfully! Check your email." });

            return BadRequest(new { Message = result });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            var token = await _authService.LoginAsync(model);

            if (token == "Invalid credentials")
                return Unauthorized(new { Message = token });

            return Ok(new { Token = token });
        }

        // --- الأندبوينت الجديدة لإضافة صلاحية لليوزر ---
        [Authorize(Roles = "Admin")] // مسموح للأدمن فقط
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            var result = await _authService.AssignRoleAsync(userId, roleName);

            if (result)
                return Ok(new { Message = $"Role '{roleName}' assigned to user successfully." });

            return BadRequest(new { Message = "Failed to assign role. Make sure User ID is correct." });
        }
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var result = await _authService.ForgotPasswordAsync(email);
            if (result == "Success") return Ok(new { Message = "Reset link sent to your email." });
            return BadRequest(new { Message = result });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            var result = await _authService.ResetPasswordAsync(model);
            if (result) return Ok(new { Message = "Password has been reset successfully." });
            return BadRequest(new { Message = "Error resetting password." });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // بنبعت البيانات من الـ model للـ Service
            var result = await _authService.ChangePasswordAsync(userId!, model.CurrentPassword, model.NewPassword);

            if (result) return Ok(new { Message = "Password changed successfully." });
            return BadRequest(new { Message = "Invalid current password or update failed." });
        }
    }
}