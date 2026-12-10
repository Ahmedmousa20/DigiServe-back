using Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace infra.Migrations;

/// <summary>
/// Design-time factory used by the EF Core tools (`dotnet ef`).
///
/// The migrations live in this assembly rather than in eservice.infrastructure, and the
/// running application never loads them -- nothing calls Migrate() at startup, so the API
/// has no reference to this project. That means the EF tools cannot reach the DbContext
/// through the API startup project any more, and this factory stands in for it.
///
/// Usage from the repository root:
///   dotnet ef migrations add &lt;Name&gt; -p eservice.migrations -s eservice.migrations -o Migrations/Tables
///   dotnet ef database update        -p eservice.migrations -s eservice.migrations
///
/// The connection string is resolved from, in order:
///   1. the ConnectionStrings__myConnection environment variable
///   2. eservice.api/appsettings.{ASPNETCORE_ENVIRONMENT}.json
///   3. eservice.api/appsettings.json
/// so it keeps using exactly the same configuration the API does.
/// </summary>
public sealed class MigrationsDbContextFactory : IDesignTimeDbContextFactory<ApplicationDBContext>
{
    public ApplicationDBContext CreateDbContext(string[] args)
    {
        var apiDirectory = Path.GetFullPath(
            Path.Combine(Directory.GetCurrentDirectory(), "..", "eservice.api")
        );
        var environment =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("myConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "No 'myConnection' connection string found. Set the "
                    + "ConnectionStrings__myConnection environment variable, or make sure "
                    + $"appsettings.{environment}.json exists in {apiDirectory}."
            );
        }

        var options = new DbContextOptionsBuilder<ApplicationDBContext>()
            .UseSqlServer(
                connectionString,
                sql => sql.MigrationsAssembly(typeof(MigrationsDbContextFactory).Assembly.FullName)
            )
            .Options;

        return new ApplicationDBContext(new HttpContextAccessor(), options);
    }
}
