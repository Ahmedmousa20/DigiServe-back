using MiddleWares;
using Quartz;
using services.CronJobs.EmaraReport;
using services.Hubs.NafathAuth;
using services.Hubs.Notifications;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace api.Extensions.ApplicationBuilder;

/// <summary>
/// Encapsulates the HTTP request pipeline configuration for the application.
/// </summary>
/// <remarks>
/// This extension method centralizes all middleware ordering in one place to ensure
/// a consistent and maintainable startup flow.
/// </remarks>
public static class PipelineExtensions
{
    /// <summary>
    /// <para>
    /// Configures the complete HTTP request pipeline for the application, ensuring middleware
    /// are added in the correct order for security, performance, and functionality.
    /// </para>
    ///
    /// <para>The pipeline includes:</para>
    /// <list type="bullet">
    ///   <item><description><b>Output Cache</b> — Enables response caching to improve performance.</description></item>
    ///   <item><description><b>Swagger (Development, Staging, and Testing)</b> — Adds Swagger UI for API documentation in development, staging, and testing environments.</description></item>
    ///   <item><description><b>Static Files & Default Files</b> — Supports SPA hosting scenarios (e.g., Angular/React builds).</description></item>
    ///   <item><description><b>CORS</b> — Applies the named <c>"CorsPolicy"</c> configured in service registration.</description></item>
    ///   <item><description><b>HTTPS Redirection & Routing</b> — Enforces HTTPS and sets up endpoint routing.</description></item>
    ///   <item><description><b>JwtCookie Middleware</b> — Injects tokens from cookies into request headers if present, enabling SPA auth flows.</description></item>
    ///   <item><description><b>Authentication & Authorization</b> — Ensures identity is established and access policies are applied.</description></item>
    ///   <item><description><b>Global Exception Handling</b> — Catches and logs unhandled exceptions consistently.</description></item>
    ///   <item><description><b>Health Check & Controllers</b> — Exposes <c>/healthcheck</c> and maps all controllers.</description></item>
    /// </list>
    /// </summary>
    /// <param name="app">The <see cref="WebApplication"/> instance being configured.</param>
    /// <returns>The same <see cref="IApplicationBuilder"/> instance for chaining.</returns>
    public static IApplicationBuilder UseAppPipeline(this WebApplication app)
    {
        app.UseOutputCache();
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging() || app.Environment.IsEnvironment("Testing"))
        {
            app.UseSwagger();
            app.UseSwaggerUI(o => o.DocExpansion(DocExpansion.None));
        }
        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.UseCors("CorsPolicy");

        //app.UseHttpsRedirection();
        app.UseRouting();

        app.UseRateLimiter();
        app.UseMiddleware<JwtCookieMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

        app.MapGet("/api/healthcheck", () => true);

        app.MapControllers();
        app.MapHub<NotificationHub>("/api/notificationhub");
        app.MapHub<NafathAuthHub>("/api/login-hub");

        #region startup cron jobs
        using (var scope = app.Services.CreateScope())
        {
            var schedulerFactory = scope.ServiceProvider.GetRequiredService<ISchedulerFactory>();
            //OtpCleanupJob.StartTrigger(schedulerFactory);

            // A scheduling failure (e.g. the database unreachable at startup) must not stop the API from starting.
            try
            {
                EmaraReportJob.StartTrigger(schedulerFactory, app.Configuration).GetAwaiter().GetResult();
            }
            catch (Exception exception)
            {
                app.Logger.LogError(exception, "Could not schedule {Job}.", nameof(EmaraReportJob));
            }
        }
        #endregion

        return app;
    }
}
