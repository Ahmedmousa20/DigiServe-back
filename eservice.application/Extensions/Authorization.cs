using System.Text.Json;
using eservice_api.Controllers.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using static eservice.application.Enum.StatusCode;

namespace eservice.application.Extensions;

public static class AuthenticationServiceExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration config,
        RsaSecurityKey issuerSigningKey
    )
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = false;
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

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        var response = new ApiResponse((int)StatusCodeValue.Unauthorized, "Unauthorized access");
                        var json = JsonSerializer.Serialize(response);
                        context.Response.StatusCode = (int)StatusCodeValue.Unauthorized;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync(json);
                    },
                    OnForbidden = context =>
                    {
                        var response = new ApiResponse(
                            (int)StatusCodeValue.denied,
                            "Access denied. You are not authorized to access this resource."
                        );
                        var json = JsonSerializer.Serialize(response);
                        context.Response.StatusCode = (int)StatusCodeValue.denied;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync(json);
                    },
                };
            });

        return services;
    }
}
