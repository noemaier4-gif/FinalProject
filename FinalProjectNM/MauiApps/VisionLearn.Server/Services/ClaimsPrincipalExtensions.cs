using System.Security.Claims;

namespace VisionLearn.Server.Services;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        string? value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (value is null || !int.TryParse(value, out int userId))
        {
            throw new UnauthorizedAccessException("User id claim is missing");
        }
        return userId;
    }
}
