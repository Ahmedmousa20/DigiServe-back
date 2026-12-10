using System.Security.Claims;
using infra.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.Certificates;
using Services.Error;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// Authentication & authorization wiring for the API:
/// JWT Bearer (default for SPA/API) + Windows Negotiate (internal SSO),
/// Active Directory group SID → role mapping, and named role policies.
/// </summary>
public static class AuthExtensions
{
    /// <summary>
    /// Registers JWT Bearer (cookie-based) + Negotiate (Windows SSO)
    /// </summary>
    public static IServiceCollection AddJwtAndNegotiateAuth(
        this IServiceCollection services,
        IConfiguration config,
        IWebHostEnvironment env
    )
    {
        // Configure JWT options
        services.Configure<JWT>(config.GetSection("JWT"));
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<JWT>>().Value);

        // Signing key from certificate
        var issuerSigningCertificate = new SigningIssuerCertificate(env);
        var issuerSigningKey = issuerSigningCertificate.GetIssuerSigningKey();

        services
            .AddAuthentication(options =>
            {
                // Default: JWT Bearer
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            // Windows SSO (internal)
            //.AddNegotiate(options =>
            //{
            //    options.Events = new Microsoft.AspNetCore.Authentication.Negotiate.NegotiateEvents
            //    {
            //        OnAuthenticated = ctx =>
            //        {
            //            Console.WriteLine($"✅ Negotiate Authenticated: {ctx.Principal.Identity?.Name}");
            //            return Task.CompletedTask;
            //        },
            //        OnAuthenticationFailed = ctx =>
            //        {
            //            Console.WriteLine($"❌ Negotiate failed: {ctx.Exception?.Message}");
            //            return Task.CompletedTask;
            //        },
            //    };
            //})
            // JWT Bearer (cookie-based)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // true in production
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = config["JWT:Issuer"],
                    ValidAudience = config["JWT:Audience"],
                    IssuerSigningKey = issuerSigningKey,
                };

                // Read token from cookie
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var services = context.HttpContext.RequestServices;

                        var cookiesPrefix = services.GetRequiredService<CookiesPrefix>();

                        var prefix = cookiesPrefix.GetCookiesPrefix();
                        if (context.Request.Cookies.ContainsKey($"eservice_access_token_{prefix}"))
                        {
                            context.Token = context.Request.Cookies[$"eservice_access_token_{prefix}"];
                        }
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        var response = ApiResponse<object>.Fail(
                            ErrorMessages.Auth_AccessDenied,
                            "Token is missing or invalid."
                        );
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsJsonAsync(response);
                    },
                    OnTokenValidated = context =>
                    {
                        var id = context.Principal?.Identity as ClaimsIdentity;
                        if (id is null)
                            return Task.CompletedTask;

                        // Map role IDs to role names
                        var existingRoleClaims = id.FindAll(ClaimTypes.Role).ToList();
                        foreach (var claim in existingRoleClaims)
                        {
                            if (RoleConstants.RoleIdToName.TryGetValue(claim.Value, out var roleName))
                            {
                                id.AddClaim(new Claim(ClaimTypes.Role, roleName));
                            }
                        }

                        return Task.CompletedTask;
                    },
                };
            });

        return services;
    }
}
