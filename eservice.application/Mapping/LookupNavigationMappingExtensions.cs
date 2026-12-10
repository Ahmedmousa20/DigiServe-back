using AutoMapper;
using core.Entities.Lookup;

namespace Services.Mapping;

internal static class LookupNavigationMappingExtensions
{
    /// <summary>
    /// Prevents AutoMapper from materializing nested <see cref="LookUp"/> graphs when mapping API models to new entities.
    /// EF would otherwise attempt INSERT into the identity column on Lookup.
    /// </summary>
    public static IMappingExpression<TSource, TDestination> IgnoreLookupNavigations<TSource, TDestination>(
        this IMappingExpression<TSource, TDestination> expression
    )
    {
        foreach (
            var property in typeof(TDestination)
                .GetProperties()
                .Where(p => typeof(LookUp).IsAssignableFrom(p.PropertyType))
        )
        {
            expression.ForMember(property.Name, opt => opt.Ignore());
        }

        return expression;
    }
}
