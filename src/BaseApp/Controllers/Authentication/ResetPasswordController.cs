using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using mindra.Models;
using mindra.Controllers.Library;
using mindra.Data;

namespace mindra.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/auth")]
    public class ResetPasswordController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly StatusCodeController _statusCodeController = new();

        public ResetPasswordController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(m => m.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return _statusCodeController.Get422(errors);
            }

            // Check token
            var tokenpw = await _context.ResetPasswords
                .FirstOrDefaultAsync(u => u.Token == request.Token);

            if (tokenpw == null)
            {
                return _statusCodeController.Get401("Invalid token");
            }

            if (tokenpw.ExpiryDate <= DateTime.UtcNow)
            {
                return _statusCodeController.Get401("Token expired");
            }

            // Get user
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.IdUser == tokenpw.IdUser);

            if (user == null)
            {
                return _statusCodeController.Get404("User");
            }

            // Update password
            user.Password = HashingPassword(request.Password);
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return _statusCodeController.SuccessResponse("Password reset successfully!");
        }

        private static string HashingPassword(string inputPassword)
        {
            using var sha256 = SHA256.Create();
            return Convert.ToBase64String(
                sha256.ComputeHash(Encoding.UTF8.GetBytes(inputPassword))
            );
        }
    }

    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "Token is required!")]
        public required string Token { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long!")]
        public required string Password { get; set; }
    }
}
