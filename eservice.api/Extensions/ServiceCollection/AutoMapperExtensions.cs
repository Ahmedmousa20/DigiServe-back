using System.Reflection;
using Application;
using Services.Mapping;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Centralizes and standardizes AutoMapper configuration for the application.
/// </para>
///
/// <para>
/// This ensures that all mapping profiles are registered in one place, avoiding
/// duplicate configuration and improving maintainability.
/// </para>
///
/// <para>The configuration includes:</para>
/// <list type="bullet">
///   <item><description>Creating a single <see cref="MapperConfiguration"/> instance for the app.</description></item>
///   <item><description>Adding your main <see cref="MappingProfile"/> to register object-object mappings.</description></item>
///   <item><description>Registering a singleton <see cref="IMapper"/> for dependency injection.</description></item>
/// </list>
/// </summary>
public static class AutoMapperExtensions
{
    /// <summary>
    /// <para>
    /// Adds and configures AutoMapper for the application using the <see cref="MappingProfile"/>.
    /// </para>
    ///
    /// <para>
    /// By registering <see cref="IMapper"/> as a singleton, the same mapping configuration is shared
    /// across the entire application for better performance and consistency.
    /// </para>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add AutoMapper to.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for method chaining.</returns>
    public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
    {
        //var mappingConfig = new MapperConfiguration(mc =>
        //{
        //    mc.AddProfile(new MappingProfile());
        //    mc.AddProfile(new TrainingCenterMappingProfile());
        //});
        services.AddAutoMapper(Assembly.GetAssembly(typeof(ApplicationDependencies)));
        //services.AddSingleton(mappingConfig.CreateMapper());
        return services;
    }
}
