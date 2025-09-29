using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace ReportAPI.Helpers;

public static class AuthHelper
{
    private static readonly Dictionary<string, string> SsoMap = new()
    {
        {
            "https://google.com", "1"
        },

        {
            "https://facebook.com", "2"
        },
        {
            "https://yandex.ru", "3"
        }
    };

    public static void GetClaims(HttpContext http, out string? sub, out string? subType)
    {
        var user = http.User;

        sub = user.FindFirst("sub")?.Value;
        sub ??= user.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
        subType = user.FindFirst("sub_type")?.Value;
    }

    public static Task OnTokenValidated(TokenValidatedContext context)
    {
        var issuer = context.Principal?.FindFirst("iss")?.Value;
        if (issuer != null && SsoMap.TryGetValue(issuer, out var subType))
        {
            var identity = (ClaimsIdentity)context.Principal!.Identity!;
            identity.AddClaim(new Claim("sub_type", subType));
        }

        return Task.CompletedTask;
    }

    public static Task OnChallenge(JwtBearerChallengeContext context)
    {
        Console.WriteLine("OnChallenge: " + context.ErrorDescription);
        return Task.CompletedTask;
    }

    public static Task OnAuthenticationFailed(AuthenticationFailedContext context)
    {
        Console.WriteLine("OnChallenge: " + context.Exception.Message);
        return Task.CompletedTask;
    }
}