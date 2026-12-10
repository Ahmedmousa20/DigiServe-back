using System.Net.Http.Headers;
using eservice.integration.Nafath.Configuration;
using eservice.integration.Nafath.Servcie;
using eservice.integration.Sadad.Tahseel.Configuration;
using eservice.integration.Sadad.Tahseel.Service;
using eservice.integration.SaudiMinistryCommerce.Configuration;
using eservice.integration.SaudiMinistryCommerce.Service;
using eservice.integration.SaudiMinistryTourism.Service;
using eservice.integration.SMS.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using static core.Enum.Enum;

namespace eservice.integration;

public static class IntegrationDependencies
{
    public static IServiceCollection RegisterIntegration(this IServiceCollection services)
    {
        services
            .AddOptions<NafathConfiguration>()
            .BindConfiguration(nameof(NafathConfiguration))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services
            .AddOptions<SMSConfiguration>()
            .BindConfiguration(nameof(SMSConfiguration))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<SaudiMinistryTourismConfiguration>()
            .BindConfiguration(nameof(SaudiMinistryTourismConfiguration))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient(
            nameof(IntegrationHttpClient.Nafath),
            (services, httpClient) =>
            {
                var cfg = services.GetRequiredService<IOptions<NafathConfiguration>>().Value;
                httpClient.BaseAddress = new(cfg.Endpoint);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    cfg.AuthenticationScheme,
                    cfg.ApiKey
                );
            }
        );

        services.AddHttpClient(
            nameof(IntegrationHttpClient.SaudiMinistryTourism),
            (services, httpClient) =>
            {
                var cfg = services.GetRequiredService<IOptions<SaudiMinistryTourismConfiguration>>().Value;
                httpClient.BaseAddress = new(cfg.Endpoint);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    "YeFI-Message-Id",
                    cfg.YeFIMessageId
                );
            }
        );
        services.AddHttpClient(
            nameof(IntegrationHttpClient.SMS),
            (services, httpClient) =>
            {
                var cfg = services.GetRequiredService<IOptions<SMSConfiguration>>().Value;
                httpClient.BaseAddress = new(cfg.Endpoint);
            }
        );
        services.AddScoped<ISaudiMinistryCommerceService, SaudiMinistryCommerceService>();
        services.AddScoped<ISaudiMinistryTourismService, SaudiMinistryTourismService>();
        services.AddScoped<ITahseelPaymentGateway, TahseelPaymentGateway>();
        services.AddScoped<INafathService, NafathService>();
        services.AddSingleton<SaudiMinistryCommerceConfiguration>();
        services.AddSingleton<TahseelConfiguration>();
        services.AddSingleton<NafathConfiguration>();
        return services;
    }
}
