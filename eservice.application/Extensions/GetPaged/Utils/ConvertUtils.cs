using System.Globalization;

namespace services.Extensions.GetPage.Utils;
/// <summary>
/// 🇸🇦 تحويلات آمنة من نصوص إلى الأنواع الشائعة (DateOnly/DateTime/Numbers...).
/// 🇬🇧 Safe conversions from strings to common types (DateOnly/DateTime/Numbers...).
/// </summary>
public static class ConvertUtils
{
    public static bool TryConvertToTargetType(string? raw, Type targetType, out object? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(raw)) return false;

        if (targetType == typeof(DateOnly))
        {
            if (DateOnly.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dExact))
            { result = dExact; return true; }

            if (DateOnly.TryParse(raw, out var dLoose))
            { result = dLoose; return true; }

            return false;
        }

        if (targetType == typeof(DateTime))
        {
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt))
            { result = dt; return true; }

            return false;
        }

        try
        {
            result = Convert.ChangeType(raw, targetType, CultureInfo.InvariantCulture);
            return true;
        }
        catch { return false; }
    }
}
#region Example Usage
/*
if (ConvertUtils.TryConvertToTargetType("2025-01-01", typeof(DateOnly), out var d)) { ... }
*/
#endregion
