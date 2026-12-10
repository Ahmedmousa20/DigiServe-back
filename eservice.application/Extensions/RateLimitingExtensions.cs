using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eservice.application.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddCustomRateLimiters(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddRateLimiter(_ =>
        {
            _.AddFixedWindowLimiter(
                policyName: "adminOtpRateLimmiter",
                options =>
                {
                    options.PermitLimit = int.Parse(configuration["OTP:RATE_LIMMITER_COUNT"]);
                    options.Window = TimeSpan.FromSeconds(
                        int.Parse(configuration["OTP:RATE_LIMMITER_SPAN_PER_SECONDS"])
                    );
                }
            );

            _.AddFixedWindowLimiter(
                policyName: "adminLoginRateLimmiter",
                options =>
                {
                    options.PermitLimit = int.Parse(configuration["OTP:RATE_LIMMITER_COUNT"]);
                    options.Window = TimeSpan.FromSeconds(
                        int.Parse(configuration["OTP:RATE_LIMMITER_SPAN_PER_SECONDS"])
                    );
                }
            );
        });

        return services;
    }
}
