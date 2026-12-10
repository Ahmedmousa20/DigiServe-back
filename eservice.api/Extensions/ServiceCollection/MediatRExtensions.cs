namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Provides centralized registration of MediatR-related services, including pipeline behaviors and
/// optional assembly scanning for handlers.
/// </para>
///
/// <para>
/// MediatR is used to implement the CQRS pattern, request/response messaging, and pipeline behaviors
/// for cross-cutting concerns (e.g., validation, logging, transaction handling).
/// </para>
///
/// <para>This extension focuses on:</para>
/// <list type="bullet">
///   <item><description><b>Pipeline Behaviors</b> — Registers the FluentValidation pipeline behavior to validate requests before reaching handlers.</description></item>
///   <item><description><b>Assembly Scanning (optional)</b> — Provides a placeholder for registering MediatR handlers via assembly scanning when needed.</description></item>
/// </list>
/// </summary>
public static class MediatRExtensions
{
    /// <summary>
    /// <para>
    /// Registers the FluentValidation pipeline behavior for MediatR requests.
    /// </para>
    ///
    /// <para>
    /// This behavior runs before each handler, ensuring that incoming requests are validated
    /// according to your FluentValidation rules.
    /// </para>
    ///
    /// <para>
    /// To enable automatic handler registration, uncomment the <c>AddMediatR(...)</c> line and specify the assembly
    /// containing your MediatR request/handler types.
    /// </para>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register MediatR services on.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddMediatRValidation(this IServiceCollection services)
    {
        // Example: enable if/when you add CQRS handlers in your Application layer
        // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationCQRSMarker).Assembly));

        // Register FluentValidation pipeline behavior
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(eserviceApi.Pipeline.ValidationBehavior<,>));

        return services;
    }
}
