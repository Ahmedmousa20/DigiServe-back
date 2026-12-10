using System.Collections;
using System.Linq.Expressions;

namespace services.Extensions.GetPage.Utils;
/// <summary>
/// 🇸🇦 أدوات مساعدة للبناء التعبيري (Expressions).
/// 🇬🇧 Expression building utilities.
/// </summary>
public static class ExpressionUtils
{
    public static bool IsComparableType(Type t)
        => t == typeof(int) || t == typeof(long) || t == typeof(short) ||
           t == typeof(decimal) || t == typeof(double) || t == typeof(float) ||
           t == typeof(DateTime) || t == typeof(DateOnly);
}
/// <summary>
/// 🇸🇦 مساعد لـ in/notIn (Contains) بأنواع Nullable/Non-Nullable.
/// 🇬🇧 Helper for in/notIn (Contains) with nullable/non-nullable types.
/// </summary>
internal static class InNotInHelper
{
    public static IQueryable<T> ApplyInNotIn<T>(
        IQueryable<T> source, ParameterExpression param, MemberExpression prop, core.Models.SharedModels.Requests.PagedRequest.FilterRule rule)
    {
        if (string.IsNullOrWhiteSpace(rule.Value)) return source;

        var targetType = Nullable.GetUnderlyingType(prop.Type) ?? prop.Type;
        var elementClrType = prop.Type;

        var listType = typeof(List<>).MakeGenericType(elementClrType);
        var list = (IList)Activator.CreateInstance(listType)!;

        var rawValues = rule.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var v in rawValues)
        {
            if (!ConvertUtils.TryConvertToTargetType(v, targetType, out var parsedObj) || parsedObj == null)
                continue;

            object? finalVal = parsedObj;
            var propUnderlying = Nullable.GetUnderlyingType(prop.Type);
            if (propUnderlying is null)
            {
                finalVal = Convert.ChangeType(parsedObj, prop.Type, System.Globalization.CultureInfo.InvariantCulture);
            }
            list.Add(finalVal);
        }

        if (list.Count == 0) return source;

        var containsGeneric = typeof(Enumerable).GetMethods()
            .First(m => m.Name == "Contains" && m.GetParameters().Length == 2)
            .MakeGenericMethod(elementClrType);

        var listConst = Expression.Constant(list, listType);
        var containsCall = Expression.Call(null, containsGeneric, listConst, prop);

        var finalBody = rule.Operator!.Equals("notIn", StringComparison.OrdinalIgnoreCase)
            ? (Expression)Expression.Not(containsCall)
            : containsCall;


        return source.Where(Expression.Lambda<Func<T, bool>>(finalBody, param));
    }
}
#region Example Usage
/*
// used internally by FilterExtensions for in/notIn operators
*/
#endregion
