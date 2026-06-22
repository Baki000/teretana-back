using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Teretana.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var id =
            user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("nameid");

        if (string.IsNullOrEmpty(id))
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        return int.Parse(id);
    }
}
