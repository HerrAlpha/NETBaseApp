using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mindra.Controllers.Library;
using mindra.Data;

namespace mindra.Controllers.Authentication
{
    [ApiController]
    [Route("api/v1/auth")]
    public class LogoutController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly AuthCheckController _auth;
        private readonly StatusCodeController _statusCodeController = new();

        public LogoutController(ApplicationDbContext context, IConfiguration configuration, AuthCheckController auth)
        {
            _context = context;
            _auth = auth;
            _configuration = configuration;
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var user = await _auth.AuthenticateAsync("user");

                var token = await _context.PersonalAccessTokens
                    .FirstOrDefaultAsync(u => u.TokenableId == user.IdUser);

                var googleToken = await _context.GoogleAuths
                    .FirstOrDefaultAsync(u => u.IdUser == user.IdUser);

                if (token != null)
                    _context.PersonalAccessTokens.Remove(token);

                if (googleToken != null)
                    _context.GoogleAuths.Remove(googleToken);

                await _context.SaveChangesAsync();

                return _statusCodeController.Delete200();
            }
            catch (UnauthorizedAccessException)
            {
                return _statusCodeController.Get401("Unauthorized access. Please log in again.");
            }
            catch
            {
                return _statusCodeController.Get400();
            }
        }
    }
}
