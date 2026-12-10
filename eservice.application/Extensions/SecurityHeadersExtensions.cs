using Microsoft.AspNetCore.Builder;

namespace eservice.application.Extensions;

public static class SecurityHeadersExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        return app.Use(
            async (context, next) =>
            {
                await next();

                if (
                    context.Response.StatusCode == 404
                    && !Path.HasExtension(context.Request.Path.Value)
                )
                {
                    context.Request.Path = "/index.html";
                    await next();
                }
            }
        );
    }
}
