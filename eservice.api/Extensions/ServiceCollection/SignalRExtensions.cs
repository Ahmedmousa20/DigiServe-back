using services.Notifications;

namespace api.Extensions.ServiceCollection;

public static class SignalRExtensions
{
    public static IServiceCollection AddSignalRConfiguration(this IServiceCollection services)
    {
        services
            .AddSignalR()
            .AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.ReferenceHandler = System
                    .Text
                    .Json
                    .Serialization
                    .ReferenceHandler
                    .IgnoreCycles;
            });
        services.AddScoped<INotificationService, NotificationService>();
        return services;
    }
}
