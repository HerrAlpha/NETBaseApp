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
    public class LoginController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly StatusCodeController _statusCodeController = new();

        public LoginController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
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

            // Cek user
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                return _statusCodeController.Get401("User not registered! Please complete registration.");
            }

            // Cek password
            if (!VerifyPassword(request.Password, user.Password))
            {
                return _statusCodeController.Get401("Invalid credentials!");
            }

            // Generate token
            var tokenController = new PersonalAccessTokenController(_configuration, _context);
            string token = tokenController.CreatePersonalAccessToken(user.IdUser, user.Name, user.Role);

            var responseData = new
            {
                user.IdUser,
                user.Name,
                user.Email,
                user.Role,
                Permissions = user.Role,
                Token = token
            };

            // Versi B — Tidak menggunakan CompanyProfiles
            return _statusCodeController.SuccessResponse("Login successful!", responseData);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            using var sha256 = SHA256.Create();
            var hashedInput = Convert.ToBase64String(
                sha256.ComputeHash(Encoding.UTF8.GetBytes(inputPassword))
            );
            return hashedInput == storedHash;
        }
    }

    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email format!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long!")]
        public string Password { get; set; }
    }
}
