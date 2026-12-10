using Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace eservice.tests;

/// <summary>
/// <c>ApplicationDBContext.OnModelCreating</c> applies every entity configuration by hand
/// (<c>ApplyConfiguration(new FooConfiguration())</c>); there is no assembly scanning. A
/// configuration that is written but never registered compiles, passes review, and then
/// silently does nothing -- the column lengths, relationships and indexes it declares are
/// simply absent from the model and from the next migration.
///
/// This test builds the model in memory (no database is contacted) and checks that every
/// IEntityTypeConfiguration in eservice.infrastructure is actually reflected in it.
/// </summary>
public class EntityConfigurationRegistrationTests
{
    private static IModel BuildModel()
    {
        DbContextOptionsBuilder<ApplicationDBContext> options = new();

        // Model building never opens a connection, so the target does not have to exist.
        options.UseSqlServer("Server=none;Database=model-only;Trusted_Connection=True");

        using ApplicationDBContext context = new(new HttpContextAccessor(), options.Options);
        return context.Model;
    }

    private static IReadOnlyList<(Type Configuration, Type Entity)> Configurations()
    {
        return typeof(ApplicationDBContext)
            .Assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false })
            .SelectMany(t =>
                t.GetInterfaces()
                    .Where(i =>
                        i.IsGenericType
                        && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)
                    )
                    .Select(i => (Configuration: t, Entity: i.GetGenericArguments()[0]))
            )
            .ToList();
    }

    [Fact]
    public void The_model_builds()
    {
        Assert.NotEmpty(BuildModel().GetEntityTypes());
    }

    [Fact]
    public void There_are_entity_configurations_to_check()
    {
        // Guards against the reflection above silently finding nothing after a refactor.
        Assert.NotEmpty(Configurations());
    }

    [Fact]
    public void Every_entity_configuration_is_applied_in_OnModelCreating()
    {
        IModel model = BuildModel();

        string[] missing = Configurations()
            .Where(c => model.FindEntityType(c.Entity) is null)
            .Select(c => $"{c.Configuration.Name} configures {c.Entity.Name}, which is not in the model")
            .OrderBy(m => m, StringComparer.Ordinal)
            .ToArray();

        Assert.True(
            missing.Length == 0,
            "These configurations are never applied. Add an ApplyConfiguration(...) call for "
                + "each one in ApplicationDBContext.OnModelCreating:"
                + Environment.NewLine
                + string.Join(Environment.NewLine, missing)
        );
    }
}
