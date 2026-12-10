using MiddleWares;
using Services.Logging;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Registers in-memory caching, output caching, and core custom middlewares/services
/// used throughout the application.
/// </para>
///
/// <para>The configuration includes:</para>
/// <list type="bullet">
///   <item><description><b>IMemoryCache</b> — Registers the built-in .NET memory cache for in-process caching.</description></item>
///   <item><description><b>Output Caching</b> — Enables output caching to improve response performance and reduce server load.</description></item>
///   <item><description><b>Custom Middlewares</b> — Adds <see cref="GlobalExceptionHandlingMiddleware"/> for global error handling and <see cref="JwtCookieMiddleware"/> to inject JWTs from cookies into headers.</description></item>
///   <item><description><b>Exception Logging Service</b> — Registers <see cref="IExceptionLoggingService"/> as a singleton for centralized exception logging.</description></item>
/// </list>
/// </summary>
public static class CachingExtensions
{
    /// <summary>
    /// <para>
    /// Adds caching services and core middlewares to the service collection.
    /// </para>
    ///
    /// <para>
    /// This includes:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>In-memory caching (<see cref="IMemoryCache"/>)</description></item>
    ///   <item><description>Output caching for response performance</description></item>
    ///   <item><description>Global exception handling and JWT cookie injection middlewares</description></item>
    ///   <item><description>Exception logging service</description></item>
    /// </list>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to configure.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddCachingAndMiddlewares(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddOutputCache();

        services.AddTransient<GlobalExceptionHandlingMiddleware>();
        services.AddTransient<JwtCookieMiddleware>();
        services.AddSingleton<IExceptionLoggingService, ExceptionLoggingService>();

        return services;
    }
}
