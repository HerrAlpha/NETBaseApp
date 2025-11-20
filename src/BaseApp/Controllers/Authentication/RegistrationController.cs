using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mindra.Controllers.Library;
using mindra.Data;
using mindra.Models;

namespace mindra.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/auth")]
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly StatusCodeController _statusCodeController = new();
        public RegistrationController(ApplicationDbContext context)
        {
            _context = context;
        }

        //ADD
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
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

            var domainExist = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email || u.Name == request.Name);

            if (domainExist != null)
            {
                return _statusCodeController.GetUser400();
            }

            var newUser = new User
            {
                // IdTenant = request.IdTenant,
                // IdDepartment = request.IdDepartment,
                Name = request.Name,
                Email = request.Email,
                Password = HashingPassword(request.Password),
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                Role = request.Role,
                Status = request.Status,
            };

            _context.Users.Add(newUser);
            var result = await _context.SaveChangesAsync();
            if (result > 0) // If the save was successful
            {
                return _statusCodeController.Post201(newUser);
            }

            return _statusCodeController.Get400();
        }

        private string HashingPassword(string inputPassword)
        {
            using var sha256 = SHA256.Create();
            var hashedInput = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(inputPassword)));
            return hashedInput;
        }

        public class RegisterRequest
        {
            [Required(ErrorMessage = "Name is required!")]
            public string Name { get; set; }
            
            [Required(ErrorMessage = "Email is required!")]
            [EmailAddress(ErrorMessage = "Invalid email format!")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Password is required!")]
            [MinLength(6, ErrorMessage = "Password must be at least 6 characters long!")]
            public string Password { get; set; }
            
            [Required(ErrorMessage = "Address is required!")]
            public string Address { get; set; }
            
            [Required(ErrorMessage = "PhoneNumber is required!")]
            public string PhoneNumber { get; set; }
            
            public string? Role { get; set; }
            
            public string? Status { get; set; }
        }
    }
}