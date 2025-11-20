using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using mindra.Models;
using mindra.Controllers.Library;
using mindra.Data;

namespace mindra.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/auth")]
    public class GoogleLoginController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly StatusCodeController _statusCodeController = new();

        public GoogleLoginController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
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

            // 1. Cek apakah email sudah ada di database
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                return _statusCodeController.Post201(false);
            }

            // 2. Cek apakah sudah ada GoogleAuth untuk user ini
            var googleAuth = await _context.GoogleAuths
                .FirstOrDefaultAsync(g => g.IdUser == user.IdUser);

            if (googleAuth == null)
            {
                // Buat entri GoogleAuth baru
                googleAuth = new GoogleAuth
                {
                    IdUser = user.IdUser,
                    GoogleId = request.GoogleId,
                    GoogleToken = request.GoogleToken,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.GoogleAuths.Add(googleAuth);
                await _context.SaveChangesAsync();
            }

            // 3. Proses login → generate token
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

            return _statusCodeController.SuccessResponse("Login successful!", responseData);
        }
    }

    public class GoogleLoginRequest
    {
        [Required(ErrorMessage = "Google ID is required!")]
        public string GoogleId { get; set; }

        [Required(ErrorMessage = "Google Token is required!")]
        public string GoogleToken { get; set; }

        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email format!")]
        public string Email { get; set; }
    }
}
