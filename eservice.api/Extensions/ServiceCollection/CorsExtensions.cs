using Services.JwtSetting;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Provides a central place to define and register a named CORS policy for the application.
/// </para>
///
/// <para>
/// This is typically used to allow requests from your SPA (e.g., Angular, React, or Capacitor apps)
/// while keeping the configuration strict and centralized.
/// </para>
///
/// <para>The configuration includes:</para>
/// <list type="bullet">
///   <item><description><b>Named Policy:</b> Registers a policy named <c>"CorsPolicy"</c> for consistent use across the app.</description></item>
///   <item><description><b>Allowed Origins:</b> Specifies a fixed list of trusted client URLs.</description></item>
///   <item><description><b>Allowed Methods & Headers:</b> Permits any HTTP method and header from these origins.</description></item>
///   <item><description><b>Credentials:</b> Enables credentialed requests for secure authenticated calls.</description></item>
/// </list>
/// </summary>
public static class CorsExtensions
{
    /// <summary>
    /// <para>
    /// Registers a named CORS policy (<c>"CorsPolicy"</c>) with strict rules suitable for SPA backends.
    /// </para>
    ///
    /// <para>
    /// This includes a fixed set of allowed origins, allows any HTTP method and header,
    /// and enables credentials.
    /// </para>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register the CORS policy on.</param>
    /// <param name="config">The application configuration providing the <c>Cors:AllowedOrigins</c> list.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration config)
    {
        var allowedOrigins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(
                "CorsPolicy",
                policy =>
                {
                    // Only the configured origins: allowing any origin together with credentials would let
                    // any site make authenticated calls with the user's cookies and read the responses.
                    policy
                        .WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()
                        .WithExposedHeaders(TokenService.SessionRefreshedHeader);
                }
            );
        });

        return services;
    }
}
