using System.IdentityModel.Tokens.Jwt;
using infra.Utilities;
using Services.JwtSetting;

namespace MiddleWares;

public class JwtCookieMiddleware(ITokenService tokenService, CookiesPrefix cookiesPrefix) : IMiddleware
{
    // Refresh only when the access token is about to expire. Refreshing on every request would rotate
    // the tokens and re-issue every auth cookie on every response.
    private static readonly TimeSpan RefreshWindow = TimeSpan.FromMinutes(5);

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var prefix = cookiesPrefix.GetCookiesPrefix();

        var accessToken = context.Request.Cookies[$"eservice_access_token_{prefix}"];
        var path = context.Request.Path;
        if (!string.IsNullOrEmpty(accessToken))
        {
            // Check if token is expired or about to expire (within 5 minutes)
            if (IsTokenExpiredOrExpiring(accessToken) && path != "/api/externalAuth/login")
            {
                // Attempt to refresh the token
                var refreshResult = await tokenService.RefreshAsync();
                if (refreshResult.Success)
                {
                    // Use the new access token
                    accessToken = refreshResult.NewAccessToken;
                }
                else
                {
                    // Refresh failed, clear cookies and redirect to login
                    tokenService.ClearAuthCookies(context);
                    context.Response.StatusCode = 401;
                    var result = ApiResponse<RefreshTokenResult>.Fail(
                        refreshResult.ErrorMessageKey,
                        refreshResult.ErrorMessage
                    );
                    await context.Response.WriteAsJsonAsync(result);
                    return;
                }
            }

            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Request.Headers.Append("Authorization", $"Bearer {accessToken}");
            }
        }

        await next(context);
    }

    private static bool IsTokenExpiredOrExpiring(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.ValidTo <= DateTime.UtcNow.Add(RefreshWindow);
        }
        catch
        {
            // Consider invalid tokens as expired
            return true;
        }
    }
}
