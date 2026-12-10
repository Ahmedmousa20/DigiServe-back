using System.Net.Http.Headers;
using System.Text;
using eservice_integration;
using integration.Client;
using integration.Configuration;
using Microsoft.Extensions.Options;

namespace api.Extensions.ServiceCollection;

public static class FlowabelExtensions
{
    public static IServiceCollection AddFlowable(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterFlowable();
        services.Configure<FlowableConfiguration>(configuration.GetSection("FlowableConfiguration"));

        services
            .AddHttpClient<IFlowableClient, FlowableClient>()
            .ConfigureHttpClient(
                (sp, client) =>
                {
                    var opts = sp.GetRequiredService<IOptions<FlowableConfiguration>>().Value;
                    client.BaseAddress = new Uri(opts.BaseUrl);
                    var byteArray = Encoding.ASCII.GetBytes($"{opts.Username}:{opts.Password}");
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                        "Basic",
                        Convert.ToBase64String(byteArray)
                    );
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                }
            );
        return services;
    }
}
