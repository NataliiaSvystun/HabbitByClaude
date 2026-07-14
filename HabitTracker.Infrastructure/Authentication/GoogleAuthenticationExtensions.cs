using System.Security.Claims;
using HabitTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Infrastructure.Authentication;

public static class GoogleAuthenticationExtensions
{
    public static AuthenticationBuilder AddGoogleOAuth(this AuthenticationBuilder builder, IConfiguration configuration)
    {
        return builder.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
        {
            options.ClientId = configuration["Authentication:Google:ClientId"] ?? string.Empty;
            options.ClientSecret = configuration["Authentication:Google:ClientSecret"] ?? string.Empty;
            options.CallbackPath = "/signin-google";

            options.Events.OnCreatingTicket = async context =>
            {
                var principal = context.Principal!;
                var providerUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var email = principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
                var displayName = principal.FindFirstValue(ClaimTypes.Name) ?? email;
                var avatarUrl = principal.FindFirstValue("urn:google:picture");

                var provisioningService = context.HttpContext.RequestServices.GetRequiredService<IExternalUserProvisioningService>();
                var localUser = await provisioningService.GetOrCreateUserAsync(
                    GoogleDefaults.AuthenticationScheme,
                    providerUserId,
                    email,
                    displayName,
                    avatarUrl,
                    context.HttpContext.RequestAborted);

                var identity = (ClaimsIdentity)principal.Identity!;
                identity.AddClaim(new Claim(HabitTracker.Application.AuthConstants.UserIdClaimType, localUser.Id.ToString()));
            };

            options.ClaimActions.MapJsonKey("urn:google:picture", "picture");
        });
    }
}
