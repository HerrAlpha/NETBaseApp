
using Microsoft.EntityFrameworkCore;
using mindra.Controllers.Library.Exceptions;
using mindra.Data;
using mindra.Models;

namespace mindra.Controllers.Library;
public class AuthCheckController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
{
    private readonly StatusCodeController _statusCodeController = new();

    /// <summary>
    /// Validates the “Bearer” header, loads the token & user,
    /// checks expiration, and returns the authenticated user.
    /// Throws UnauthorizedAccessException on any failure.
    /// </summary>
    public async Task<User> AuthenticateAsync(string requiredAbilites)
    {
        var req = httpContextAccessor.HttpContext!.Request;

        if (!req.Headers.TryGetValue("Authorization", out var header))
            throw new AuthenticationException("Access token missing.");

        var bearer = header.ToString();
        if (string.IsNullOrWhiteSpace(bearer) || !bearer.StartsWith("Bearer "))
            throw new AuthenticationException("Invalid access token format.");

        var tokenValue = bearer["Bearer ".Length..].Trim();
        var token = await context.PersonalAccessTokens
                                  .FirstOrDefaultAsync(t => t.Token == tokenValue);
        if (token == null)
            throw new AuthenticationException("Personal token not found.");

        if (token.ExpiresAt < DateTime.UtcNow)
        {
            context.PersonalAccessTokens.Remove(token);
            await context.SaveChangesAsync();
            throw new AuthenticationException("Personal token expired.");
        }

        var user = await context.Users
                                 .FirstOrDefaultAsync(u => u.IdUser == token.TokenableId);
        if (user == null)
            throw new AuthenticationException("User not found.");

        if (requiredAbilites == "mindra" && (token.Abilities != "mindra" || user.Role != "mindra"))
            throw new AuthenticationException("Token abilities or user role is not mindra.");

        return user;
    }
}
