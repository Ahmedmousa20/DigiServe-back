using System.Linq.Expressions;
using core.Models.SharedModels.Requests.PagedRequest;
using services.Extensions.GetPage.Utils;

namespace services.Extensions.GetPage.Filters;
/// <summary>
/// 🇸🇦 فلاتر المدى: >= From && <= To للأنواع القابلة للمقارنة.
/// 🇬🇧 Range filters: >= From && <= To for comparable types.
/// </summary>
public static class RangeFilterExtensions
{
    public static IQueryable<T> ApplyRangeFilter<T>(this IQueryable<T> source, RangeFilterRule rule)
    {
        var param = Expression.Parameter(typeof(T), "x");
        MemberExpression prop;
        try { prop = Expression.PropertyOrField(param, rule.Field!); }
        catch { return source; }

        var propClrType = prop.Type;
        var targetType = Nullable.GetUnderlyingType(propClrType) ?? propClrType;

        if (!string.IsNullOrWhiteSpace(rule.From)
            && ConvertUtils.TryConvertToTargetType(rule.From, targetType, out var fromVal)
            && fromVal is not null
            && ExpressionUtils.IsComparableType(targetType))
        {
            var fromConst = Expression.Constant(fromVal, propClrType);
            var ge = Expression.GreaterThanOrEqual(prop, fromConst);
            source = source.Where(Expression.Lambda<Func<T, bool>>(ge, param));
        }

        if (!string.IsNullOrWhiteSpace(rule.To)
            && ConvertUtils.TryConvertToTargetType(rule.To, targetType, out var toVal)
            && toVal is not null
            && ExpressionUtils.IsComparableType(targetType))
        {
            var toConst = Expression.Constant(toVal, propClrType);
            var le = Expression.LessThanOrEqual(prop, toConst);
            source = source.Where(Expression.Lambda<Func<T, bool>>(le, param));
        }

        return source;
    }
}

#region Example Usage
/*
q = q.ApplyRangeFilter(new RangeFilterRule { Field="CreatedAt", From="2025-01-01", To="2025-12-31" });
*/
#endregion
