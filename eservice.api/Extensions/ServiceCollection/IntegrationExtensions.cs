using eservice.integration;
using eservice.integration.Sadad.Tahseel.Configuration;
using eservice.integration.SaudiMinistryCommerce.Configuration;

namespace api.Extensions.ServiceCollection;

public static class IntegrationExtensions
{
    public static IServiceCollection AddIntegrations(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterIntegration();
        services.Configure<SaudiMinistryCommerceConfiguration>(
            configuration.GetSection(nameof(SaudiMinistryCommerceConfiguration))
        );
        services.Configure<TahseelConfiguration>(configuration.GetSection(nameof(TahseelConfiguration)));
        return services;
    }
}
