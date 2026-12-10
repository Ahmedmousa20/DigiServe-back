namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Provides a centralized place to register and configure <see cref="IHttpClientFactory"/> for the application.
/// </para>
///
/// <para>
/// Using the built-in <c>AddHttpClient()</c> extension sets up the factory for creating typed,
/// named, or dynamic <see cref="HttpClient"/> instances with DI support.
/// </para>
///
/// <para>This configuration enables:</para>
/// <list type="bullet">
///   <item><description><b>Factory-based HttpClient creation</b> — Prevents socket exhaustion by using a shared <see cref="IHttpMessageHandlerFactory"/> internally.</description></item>
///   <item><description><b>Typed Clients</b> — You can add typed clients for external services in one place.</description></item>
///   <item><description><b>Named Clients</b> — Supports registering multiple HttpClients with different configurations by name.</description></item>
///   <item><description><b>Centralized Config</b> — Keeps all HttpClient setup in one place, improving maintainability.</description></item>
/// </list>
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// <para>
    /// Registers <see cref="IHttpClientFactory"/> using the built-in <c>AddHttpClient()</c> method.
    /// </para>
    ///
    /// <para>
    /// This enables the use of typed or named HttpClients throughout the application.
    /// Additional client registrations can be chained here as the application grows.
    /// </para>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register HttpClient factory on.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddHttpClients(this IServiceCollection services)
    {
        services.AddHttpClient();
        return services;
    }
}
