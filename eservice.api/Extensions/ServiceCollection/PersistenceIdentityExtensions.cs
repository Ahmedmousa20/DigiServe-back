// NOTE: Adjust these using directives to where your Identity types actually live.
using Infrastructure.Configuration; // for ApplicationUser, ApplicationRole
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Services.Generic;

namespace api.Extensions.ServiceCollection;

/// <summary>
/// <para>
/// Wires up Entity Framework Core persistence and ASP.NET Core Identity with the application's data types.
/// </para>
///
/// <para>
/// This extension method centralizes all persistence- and identity-related registrations to keep
/// <c>Program.cs</c> clean and maintainable.
/// </para>
///
/// <para>The configuration includes:</para>
/// <list type="bullet">
///   <item><description><b>Infrastructure Persistence</b> — Invokes your custom <c>ImplementPersistence</c> method for infrastructure-level registrations.</description></item>
///   <item><description><b>DbContext Registration</b> — Registers <see cref="ApplicationDBContext"/> against SQL Server using the configured connection string.</description></item>
///   <item><description><b>Generic Service</b> — Registers <see cref="IGenericService{TEntity, TDto, TFilter, TKey}"/> as a scoped dependency.</description></item>
///   <item><description><b>ASP.NET Core Identity</b> — Configures Identity to use <see cref="ApplicationUser"/> and <see cref="ApplicationRole"/> with Entity Framework stores and default token providers.</description></item>
/// </list>
/// </summary>
public static class PersistenceIdentityExtensions
{
    /// <summary>
    /// <para>
    /// Registers all persistence and identity services required by the application.
    /// </para>
    ///
    /// <para>
    /// This includes EF Core DbContext, custom infrastructure persistence, generic services,
    /// and Identity with application-specific user and role types.
    /// </para>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to configure.</param>
    /// <param name="config">The application <see cref="IConfiguration"/> containing the connection string.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddPersistenceAndIdentity(this IServiceCollection services, IConfiguration config)
    {
        // Register infrastructure-level persistence (custom method)
        services.ImplementPersistence(config);

        // Register EF Core DbContext
        // MigrationsAssembly names eservice.migrations, which this project deliberately does
        // not reference -- nothing applies migrations at runtime, so the API never loads it.
        // Naming it here is a guard rail: an `dotnet ef` invocation that uses eservice.api as
        // the startup project now fails with "Unable to find assembly 'eservice.migrations'"
        // instead of silently scaffolding a migration that recreates the whole schema.
        // Use: dotnet ef <cmd> -p eservice.migrations -s eservice.migrations
        services.AddDbContext<ApplicationDBContext>(options =>
            options.UseSqlServer(
                config.GetConnectionString("myConnection"),
                sql => sql.MigrationsAssembly("eservice.migrations")
            )
        );

        // Register open-generic service
        services.AddScoped(typeof(IGenericService<,,,>), typeof(GenericService<,,,>));

        // Register Identity with ApplicationUser & ApplicationRole
        services
            .AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                // Keep default token provider; tweak password/lockout here if needed.
                options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;
            })
            .AddEntityFrameworkStores<ApplicationDBContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
