using services.Configurations;

namespace api.Extensions.ServiceCollection;

public static class OTPExtensions
{
    public static IServiceCollection AddOTPs(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OTPConfiguration>(configuration.GetSection(nameof(OTPConfiguration)));
        services.AddSingleton<OTPConfiguration>();
        return services;
    }
}
