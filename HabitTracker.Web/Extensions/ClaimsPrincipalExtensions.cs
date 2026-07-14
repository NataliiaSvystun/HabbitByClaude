using System.Security.Claims;
using HabitTracker.Application;

namespace HabitTracker.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(AuthConstants.UserIdClaimType)?.Value
            ?? throw new InvalidOperationException("User id claim is missing.");

        return Guid.Parse(value);
    }
}
