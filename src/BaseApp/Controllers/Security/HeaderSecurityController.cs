using mindra.Controllers.Library;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace mindra.Controllers.Security;
public class HeaderSecurityController(
    StatusCodeController statusCodeController,
    IHttpContextAccessor httpContextAccessor)
{
    public IActionResult ValidateTokenOwnership(string userId, string requiredRole)
    {
        var context = httpContextAccessor.HttpContext;
        if (context == null)
        {
            return statusCodeController.Get500();
        }

        if (!context.Request.Headers.TryGetValue("Authorization", out StringValues token) || string.IsNullOrWhiteSpace(token))
        {
            return statusCodeController.Get401("Unauthorized: Token is missing");
        }

        var validationResult = TokenService.ValidateToken(token.ToString(), userId, requiredRole);
        
        if (!validationResult.IsValid)
        {
            return statusCodeController.Get403();
        }
        
        return statusCodeController.Get200(new { message = "Authorized", role = validationResult.Role });
    }
}

public static class TokenService
{
    public static (bool IsValid, string Role) ValidateToken(string token, string userId, string requiredRole)
    {
        // Simulasi validasi token berdasarkan ID pengguna dan peran
        string storedUserId = "user123"; // Simulasi user ID dari token
        string storedRole = "admin"; // Simulasi role dari token
        
        bool isValid = token == $"valid-token-for-{storedUserId}" && userId == storedUserId;
        bool hasRequiredRole = storedRole == requiredRole;
        
        return (isValid && hasRequiredRole, storedRole);
    }
}
