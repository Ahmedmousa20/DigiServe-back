using System.Linq.Expressions;
using core.Models.SharedModels.Requests.PagedRequest;
using services.Extensions.GetPage.Utils;

namespace services.Extensions.GetPage.Filters;
/// <summary>
/// 🇸🇦 فلاتر قيم مفردة ( =, !=, >, contains, in/notIn, isNull... ).
/// 🇬🇧 Single-value filters (=, !=, >, contains, in/notIn, isNull...).
/// </summary>
public static class FilterExtensions
{
    /// <summary>
    /// 🇸🇦 يطبق فلاتر بسيطة + فلاتر مدى بقائمة بيضاء اختيارية.
    /// 🇬🇧 Applies basic + range filters with optional whitelist.
    /// </summary>
    public static IQueryable<T> ApplyAllFilters<T>(
        this IQueryable<T> source,
        IEnumerable<FilterRule>? filters,
        IEnumerable<RangeFilterRule>? rangeFilters,
        IEnumerable<string>? allowedFields = null)
    {
        filters ??= Enumerable.Empty<FilterRule>();
        rangeFilters ??= Enumerable.Empty<RangeFilterRule>();

        if (allowedFields is not null)
        {
            var allow = new HashSet<string>(allowedFields, StringComparer.OrdinalIgnoreCase);
            filters = filters.Where(f => allow.Contains(f.Field));
            rangeFilters = rangeFilters.Where(r => allow.Contains(r.Field));
        }

        foreach (var f in filters) source = source.ApplySingleFilter(f);
        foreach (var rf in rangeFilters) source = source.ApplyRangeFilter(rf);
        return source;
    }

    private static IQueryable<T> ApplySingleFilter<T>(this IQueryable<T> source, FilterRule rule)
    {
        var param = Expression.Parameter(typeof(T), "x");
        MemberExpression prop;
        try { prop = Expression.PropertyOrField(param, rule.Field!); }
        catch { return source; }

        var propClrType = prop.Type;
        var targetType = Nullable.GetUnderlyingType(propClrType) ?? propClrType;

        if (string.Equals(rule.Operator, "isNull", StringComparison.OrdinalIgnoreCase))
        {
            var isNullBody = Expression.Equal(prop, Expression.Constant(null, propClrType));
            return source.Where(Expression.Lambda<Func<T, bool>>(isNullBody, param));
        }

        if (string.Equals(rule.Operator, "isNotNull", StringComparison.OrdinalIgnoreCase))
        {
            var isNotNullBody = Expression.NotEqual(prop, Expression.Constant(null, propClrType));
            return source.Where(Expression.Lambda<Func<T, bool>>(isNotNullBody, param));
        }

        if (string.Equals(rule.Operator, "in", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(rule.Operator, "notIn", StringComparison.OrdinalIgnoreCase))
        {
            return InNotInHelper.ApplyInNotIn(source, param, prop, rule);
        }

        if (!ConvertUtils.TryConvertToTargetType(rule.Value, targetType, out var typed) || typed is null)
            return source;

        var constant = Expression.Constant(typed, propClrType);

        Expression? body = rule.Operator switch
        {
            "=" or "==" => Expression.Equal(prop, constant),
            "!=" or "<>" => Expression.NotEqual(prop, constant),
            ">" => ExpressionUtils.IsComparableType(targetType) ? Expression.GreaterThan(prop, constant) : null,
            ">=" => ExpressionUtils.IsComparableType(targetType) ? Expression.GreaterThanOrEqual(prop, constant) : null,
            "<" => ExpressionUtils.IsComparableType(targetType) ? Expression.LessThan(prop, constant) : null,
            "<=" => ExpressionUtils.IsComparableType(targetType) ? Expression.LessThanOrEqual(prop, constant) : null,
            "contains" or "startsWith" or "endsWith" => BuildStringMatchExpression(prop, rule.Operator!, rule.Value ?? ""),
            _ => null
        };

        if (body is null) return source;
        return source.Where(Expression.Lambda<Func<T, bool>>(body, param));
    }

    private static Expression? BuildStringMatchExpression(Expression prop, string op, string raw)
    {
        if (prop.Type != typeof(string)) return null;

        var safeProp = Expression.Coalesce(prop, Expression.Constant(""));
        var toLower = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
        var left = Expression.Call(safeProp, toLower);
        var right = Expression.Constant(raw.ToLower());

        var m = op switch
        {
            "contains" => typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!,
            "startsWith" => typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!,
            "endsWith" => typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) })!,
            _ => throw new InvalidOperationException("Unsupported string operator")
        };

        return Expression.Call(left, m, right);
    }
}

#region Example Usage
/*
q = q.ApplyAllFilters(req.Filters, req.RangeFilters, allowedFields: new[] { "CityId", "IsActive", "CreatedAt" });
*/
#endregion
