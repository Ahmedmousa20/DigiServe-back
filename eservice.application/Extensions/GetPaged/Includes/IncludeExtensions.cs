using System.Reflection;
using core.Models.SharedModels.Requests.PagedRequest;
using Microsoft.EntityFrameworkCore;

namespace services.Extensions.GetPage.Includes;
/// <summary>
/// 🇸🇦 امتدادات لتطبيق Include بنمط آمن مع قائمة بيضاء اختيارية.
/// 🇬🇧 Extensions to apply string Includes safely with an optional whitelist.
/// </summary>
public static class IncludeExtensions
{
    /// <summary>
    /// 🇸🇦 يطبق Includes بالاسم النصي، ويتحقق من وجود الخاصية. 
    /// 🇬🇧 Applies string-based Includes and validates property existence.
    /// </summary>
    public static IQueryable<T> ApplyIncludes<T>(
        this IQueryable<T> source,
        IEnumerable<IncludeSpec>? includes,
        IEnumerable<string>? allowedIncludes = null) where T : class
    {
        if (includes is null) return source;

        var navs = includes
            .Where(i => !string.IsNullOrWhiteSpace(i.Table))
            .Select(i => i.Table!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (navs.Count == 0) return source;

        if (allowedIncludes is not null)
        {
            var allowed = new HashSet<string>(allowedIncludes, StringComparer.OrdinalIgnoreCase);
            navs = navs.Where(allowed.Contains).ToList();
            if (navs.Count == 0) return source;
        }

        var t = typeof(T);
        foreach (var nav in navs)
        {
            var p = t.GetProperty(nav, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (p is null) continue; // لا تكتم Exceptions بصمت
            source = source.Include(nav);
        }

        return source;
    }
}

#region Example Usage
/*
q = q.ApplyIncludes(req.Includes, allowedIncludes: new[] { "Department", "JobTitle" });
*/
#endregion

