using Microsoft.OpenApi.Models;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Registers and configures Swagger (OpenAPI) for the application, including a Bearer (JWT) security scheme
/// so that authenticated endpoints can be tested directly through the Swagger UI.
/// </para>
///
/// <para>
/// This centralizes API documentation configuration and ensures a consistent developer experience.
/// </para>
///
/// <para>The configuration includes:</para>
/// <list type="bullet">
///   <item><description><b>OpenAPI Endpoint Generation</b> — Registers the minimal API explorer for endpoint discovery.</description></item>
///   <item><description><b>Swagger Generator</b> — Enables generation of the Swagger UI and OpenAPI documentation.</description></item>
///   <item><description><b>Bearer Authentication Scheme</b> — Configures JWT-based authentication for the Swagger UI via an <see cref="OpenApiSecurityScheme"/>.</description></item>
///   <item><description><b>Global Security Requirement</b> — Ensures the Bearer scheme applies to all endpoints unless overridden.</description></item>
/// </list>
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// <para>
    /// Adds and configures Swagger/OpenAPI for the application with a global Bearer security scheme.
    /// </para>
    ///
    /// <para>
    /// This allows developers and testers to authenticate within Swagger UI using JWT tokens and
    /// make authorized calls without external tools.
    /// </para>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register Swagger services on.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                }
            );

            c.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                        },
                        Array.Empty<string>()
                    },
                }
            );
        });

        return services;
    }
}
