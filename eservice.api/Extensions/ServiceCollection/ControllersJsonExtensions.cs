using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Services.Error;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Registers MVC controllers with a consistent set of JSON serialization options and applies a global authorization requirement.
/// </para>
///
/// <para>
/// This extension also standardizes the format of validation error responses returned by model binding failures,
/// ensuring consistent API behavior.
/// </para>
///
/// <para>The configuration includes:</para>
/// <list type="bullet">
///   <item><description><b>Global Authorization</b> — Adds a <see cref="AuthorizeFilter"/> so that all endpoints require authentication unless explicitly marked with <c>[AllowAnonymous]</c>.</description></item>
///   <item><description><b>JSON Options</b> — Uses camelCase, disables reference loops, and enforces strict unmapped member handling.</description></item>
///   <item><description><b>Model State Error Formatting</b> — Converts validation errors into a standardized <see cref="ApiResponse{T}"/> payload.</description></item>
/// </list>
/// </summary>
public static class ControllersJsonExtensions
{
    /// <summary>
    /// <para>
    /// Adds and configures MVC controllers with standardized JSON serialization and model validation behavior.
    /// </para>
    ///
    /// <para>The following are applied:</para>
    /// <list type="bullet">
    ///   <item><description>Global authorization via <see cref="AuthorizeFilter"/>.</description></item>
    ///   <item><description>System.Text.Json settings for camelCase, no reference loops, and strict unmapped members.</description></item>
    ///   <item><description>Custom validation error responses shaped into <see cref="ApiResponse{T}"/> format.</description></item>
    /// </list>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add controllers and JSON settings to.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddControllersAndJson(this IServiceCollection services)
    {
        services
            .AddControllers(options =>
            {
                options.Filters.Add(new AuthorizeFilter());
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errorDetails = context
                        .ModelState.Where(x => x.Value!.Errors.Count > 0)
                        .ToDictionary(kvp => kvp.Key, kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

                    var response = ApiResponse<object>.Fail(
                        ErrorMessages.ValidationFailed,
                        ErrorMessages.GetDefaultMessage(ErrorMessages.ValidationFailed),
                        errorDetails
                    );

                    return new BadRequestObjectResult(response);
                };
            });

        return services;
    }
}
