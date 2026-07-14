using System.Security.Claims;
using System.Text.Json;
using HabitTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Infrastructure.Authentication;

public static class GitHubAuthenticationExtensions
{
    public const string SchemeName = "GitHub";

    public static AuthenticationBuilder AddGitHubOAuth(this AuthenticationBuilder builder, IConfiguration configuration)
    {
        return builder.AddOAuth(SchemeName, SchemeName, options =>
        {
            options.ClientId = configuration["Authentication:GitHub:ClientId"] ?? string.Empty;
            options.ClientSecret = configuration["Authentication:GitHub:ClientSecret"] ?? string.Empty;
            options.CallbackPath = "/signin-github";

            options.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
            options.TokenEndpoint = "https://github.com/login/oauth/access_token";
            options.UserInformationEndpoint = "https://api.github.com/user";

            options.Scope.Add("read:user");
            options.Scope.Add("user:email");

            options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "id");
            options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
            options.ClaimActions.MapJsonKey("urn:github:login", "login");
            options.ClaimActions.MapJsonKey("urn:github:avatar", "avatar_url");

            options.Events = new OAuthEvents
            {
                OnCreatingTicket = async context =>
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", context.AccessToken);
                    request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    request.Headers.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("HabitTracker", "1.0"));

                    using var response = await context.Backchannel.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, context.HttpContext.RequestAborted);
                    response.EnsureSuccessStatusCode();

                    using var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync(context.HttpContext.RequestAborted));
                    context.RunClaimActions(user.RootElement);

                    var email = user.RootElement.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
                    if (string.IsNullOrEmpty(email))
                    {
                        email = await GetPrimaryEmailAsync(context);
                    }

                    var providerUserId = user.RootElement.GetProperty("id").GetRawText();
                    var displayName = user.RootElement.TryGetProperty("name", out var nameProp) && !string.IsNullOrWhiteSpace(nameProp.GetString())
                        ? nameProp.GetString()!
                        : user.RootElement.GetProperty("login").GetString()!;
                    var avatarUrl = user.RootElement.TryGetProperty("avatar_url", out var avatarProp) ? avatarProp.GetString() : null;

                    var provisioningService = context.HttpContext.RequestServices.GetRequiredService<IExternalUserProvisioningService>();
                    var localUser = await provisioningService.GetOrCreateUserAsync(
                        SchemeName,
                        providerUserId,
                        email ?? string.Empty,
                        displayName,
                        avatarUrl,
                        context.HttpContext.RequestAborted);

                    var identity = (ClaimsIdentity)context.Principal!.Identity!;
                    identity.AddClaim(new Claim(HabitTracker.Application.AuthConstants.UserIdClaimType, localUser.Id.ToString()));
                }
            };
        });
    }

    private static async Task<string?> GetPrimaryEmailAsync(OAuthCreatingTicketContext context)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user/emails");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", context.AccessToken);
        request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("HabitTracker", "1.0"));

        using var response = await context.Backchannel.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, context.HttpContext.RequestAborted);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        using var emails = JsonDocument.Parse(await response.Content.ReadAsStringAsync(context.HttpContext.RequestAborted));
        foreach (var entry in emails.RootElement.EnumerateArray())
        {
            if (entry.TryGetProperty("primary", out var primary) && primary.GetBoolean())
            {
                return entry.GetProperty("email").GetString();
            }
        }

        return null;
    }
}
