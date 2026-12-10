// using System.Threading.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace api.Extensions.ServiceCollection;

public static class RateLimitExtensions
{
    public const string SecurityRateLimitPolicyName = "SecurityRateLimitPolicy";
    public const int SecurityRateLimitPolicyCount = 3;
    public const int SecurityRateLimitPolicyWindowMinutes = 1;

    // Hit on every pause while typing in the registration form, so it needs far more headroom
    // than the security policy while still capping how fast identifiers can be probed.
    public const string AvailabilityRateLimitPolicyName = "AvailabilityRateLimitPolicy";
    public const int AvailabilityRateLimitPolicyCount = 30;
    public const int AvailabilityRateLimitPolicyWindowMinutes = 1;

    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.AddPolicy(
                SecurityRateLimitPolicyName,
                httpContext =>
                    PerIpFixedWindow(httpContext, SecurityRateLimitPolicyCount, SecurityRateLimitPolicyWindowMinutes)
            );
            options.AddPolicy(
                AvailabilityRateLimitPolicyName,
                httpContext =>
                    PerIpFixedWindow(
                        httpContext,
                        AvailabilityRateLimitPolicyCount,
                        AvailabilityRateLimitPolicyWindowMinutes
                    )
            );
            options.RejectionStatusCode = 429;
        });

        // Request body size limits kept — unrelated to request rate.
        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 5 * 1024 * 1024;
        });
        services.Configure<KestrelServerOptions>(options =>
        {
            options.Limits.MaxRequestBodySize = 5 * 1024 * 1024;
        });
        services.Configure<IISServerOptions>(options =>
        {
            options.MaxRequestBodySize = 50 * 1024 * 1024;
        });

        return services;
    }

    private static RateLimitPartition<string> PerIpFixedWindow(
        HttpContext httpContext,
        int permitLimit,
        int windowMinutes
    )
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            ipAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(windowMinutes),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            }
        );
    }
}
