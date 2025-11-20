using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using mindra.Models;
using mindra.Controllers.Library;
using mindra.Data;
using System.Security.Cryptography;
using System.Text;

namespace mindra.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/auth")]
    public class GoogleRegisterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly StatusCodeController _statusCodeController = new();

        public GoogleRegisterController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("google-register")]
        public async Task<IActionResult> GoogleRegister([FromBody] GoogleRegisterRequest request)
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
                // Jika user belum ada, buat entri baru
                var newUserId = Guid.NewGuid();
                user = new User
                {
                    IdUser = newUserId,
                    Name = request.Name,
                    Email = request.Email,
                    Password = HashingPassword(request.Password), // Pastikan hash password jika diperlukan
                    PhoneNumber = request.PhoneNumber,
                    Address = request.Address,
                    Role = "user",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Simpan Google ID dan Token
                var newGoogleAuth = new GoogleAuth
                {
                    IdUser = newUserId,
                    GoogleId = request.GoogleId,
                    GoogleToken = request.GoogleToken,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.GoogleAuths.Add(newGoogleAuth);
                await _context.SaveChangesAsync();
            }
            else
            {
                // Cek apakah sudah ada GoogleAuth
                var googleAuth = await _context.GoogleAuths
                    .FirstOrDefaultAsync(g => g.IdUser == user.IdUser);

                if (googleAuth == null)
                {
                    // Jika belum ada, tambahkan Google ID dan Token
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

                // Cek apakah data user sudah lengkap (phoneNumber, address, password)
                bool isUserDataComplete = !string.IsNullOrEmpty(user.PhoneNumber) &&
                                          !string.IsNullOrEmpty(user.Address) &&
                                          !string.IsNullOrEmpty(user.Password);

                if (!isUserDataComplete)
                {
                    // Lengkapi informasi user jika masih ada yang kosong
                    user.PhoneNumber = string.IsNullOrEmpty(user.PhoneNumber) ? request.PhoneNumber : user.PhoneNumber;
                    user.Address = string.IsNullOrEmpty(user.Address) ? request.Address : user.Address;
                    user.Password = string.IsNullOrEmpty(user.Password) ? request.Password : user.Password;

                    user.UpdatedAt = DateTime.UtcNow;
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                }
            }

            // 2. Lanjutkan proses login seperti biasa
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

            return _statusCodeController.SuccessResponse("Registration & login successful!", responseData);
        }
    private string HashingPassword(string inputPassword)
        {
            using var sha256 = SHA256.Create();
            var hashedInput = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(inputPassword)));
            return hashedInput;
        }
    }


    public class GoogleRegisterRequest
    {
        [Required(ErrorMessage = "Google ID is required!")]
        public string GoogleId { get; set; }

        [Required(ErrorMessage = "Google Token is required!")]
        public string GoogleToken { get; set; }

        [Required(ErrorMessage = "Name is required!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email format!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone Number is required!")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Address is required!")]
        public string Address { get; set; }
    }
}
