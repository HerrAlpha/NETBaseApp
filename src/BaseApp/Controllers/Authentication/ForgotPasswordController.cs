using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using mindra.Models;
using mindra.Controllers.Library;
using mindra.Data;
using MimeKit;
using MailKit.Net.Smtp;

namespace mindra.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/auth")]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly StatusCodeController _statusCodeController = new();

        public ForgotPasswordController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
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

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                return _statusCodeController.Get401("User not registered! Please register first.");
            }

            // var permissions = await _context.UserPermissions
            //     .Where(up => up.IdUser == user.IdUser)
            //     .Select(up => up.Permission)
            //     .ToListAsync();
            //
            // string abilities = string.Join(",", permissions);

            var tokenController = new PersonalAccessTokenController(_configuration, _context);
            string token = tokenController.CreatePersonalAccessToken(user.IdUser, user.Name, user.Role);

            string domain = $"{Request.Scheme}://{Request.Host}"; 
            string resetLink = $"{domain}/api/v1/auth/reset-password?token={token}";
            string emailBody = $"<p>Click the link below to reset your password:</p><a href='{resetLink}'>Reset Password</a>";

           try
            {
                SendEmail(user.Email, "Password Reset Request", emailBody);
            }
            catch (Exception ex)
            {
                return _statusCodeController.Get422(ex.Message);
            }

            var newResetPassword = new ResetPassword
            {
                IdUser = user.IdUser,
                Token = token,
            };
            _context.ResetPasswords.Add(newResetPassword);
            var result = await _context.SaveChangesAsync();

            var responseData = new
            {
                reset_link = resetLink
            };

            return _statusCodeController.SuccessResponse("Success! Check your email for the reset link.", responseData);
        }

        private void SendEmail(string toEmail, string subject, string body)
        {
            var smtpUser = _configuration["SMTP:User"];
            var smtpPass = _configuration["SMTP:Password"];
            var smtpHost = _configuration["SMTP:Host"];
            var smtpPort = int.Parse(_configuration["SMTP:Port"]);

            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("Your App Name", "your-email@gmail.com")); // Sender email
            emailMessage.To.Add(new MailboxAddress("", toEmail)); // Receiver email
            emailMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            emailMessage.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            client.Connect(smtpHost, smtpPort, false); // SMTP server and port
            client.Authenticate(smtpUser, smtpPass); // Email & App Password
            client.Send(emailMessage);
            client.Disconnect(true);
        }

    }

    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Invalid email format!")]
        public string Email { get; set; }
    }
}
