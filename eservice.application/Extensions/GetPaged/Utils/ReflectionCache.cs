using System.Collections.Concurrent;
using System.Reflection;

namespace services.Extensions.GetPage.Utils;
/// <summary>
/// 🇸🇦 كاش بسيط لخرائط خصائص الأنواع لتقليل كلفة الـ Reflection.
/// 🇬🇧 Simple cache for type property maps to reduce reflection overhead.
/// </summary>
public static class ReflectionCache
{
    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> _propMapCache = new();

    public static Dictionary<string, PropertyInfo> GetPropertyMapCached(Type t)
        => _propMapCache.GetOrAdd(t, static tt =>
            tt.GetProperties(BindingFlags.Instance | BindingFlags.Public)
              .Where(p => p.CanRead)
              .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase)
        );
}
#region Example Usage
/*
var map = ReflectionCache.GetPropertyMapCached(typeof(User));
var hasId = map.ContainsKey("Id");
*/
#endregion
