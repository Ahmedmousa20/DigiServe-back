using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace services.Extensions.GetPage.Projection;
/// <summary>
/// بناء Projection ديناميكي: يحوّل قائمة أعمدة نصّية إلى
///     x => new TModel { Dest = x.Nav.Prop, ... }
/// قواعد الأعمدة:
///   - "Prop"
///   - "Nav.Prop"
///   - "Nav.Prop as Alias"
///   - "Nav.Prop:Alias"
///
/// ملاحظات:
///   - يدعم WhiteList اختيارية للمسارات (المصدر) وخصائص الموديل (الوجهة).
///   - يُفترض أن المسار ينتهي بقيمة Scalar أو Property قابلة للإسقاط.
///   - لا يدعم مجموعات بالمنتصف (Collections) كأجزاء من المسار.
/// </summary>
public static class DynamicSelectExtensions
{
    // كاش لخرائط الخصائص لتقليل Reflection
    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> _propMapCache = new(
        concurrencyLevel: Environment.ProcessorCount, capacity: 64
    );

    private static Dictionary<string, PropertyInfo> GetPropertyMapCached(Type t)
    {
        return _propMapCache.GetOrAdd(t, static tt =>
            tt.GetProperties(BindingFlags.Instance | BindingFlags.Public)
              .Where(p => p.CanRead)
              .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase)
        );
    }

    // Parse بند واحد من select: "Nav.Prop as Alias" | "Nav.Prop:Alias" | "Prop"
    private static (string SourcePath, string DestName) ParseColumnSpec(string raw)
    {
        raw = raw.Trim();
        if (string.IsNullOrEmpty(raw)) return ("", "");

        // ادعم "as" أو ":" كـ alias separator
        var lower = raw.ToLowerInvariant();
        int asIdx = lower.IndexOf(" as ");
        if (asIdx >= 0)
        {
            var left = raw[..asIdx].Trim();
            var right = raw[(asIdx + 4)..].Trim();
            return (left, right);
        }

        var colonIdx = raw.IndexOf(':');
        if (colonIdx >= 0)
        {
            var left = raw[..colonIdx].Trim();
            var right = raw[(colonIdx + 1)..].Trim();
            return (left, right);
        }

        // بدون alias → اسم الهدف = آخر جزء من المسار
        var parts = raw.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var dest = parts[^1];
        return (raw, dest);
    }

    // يبني MemberExpression لمسار "A.B.C" بدءًا من x
    private static Expression? BuildMemberAccess(Expression root, string sourcePath)
    {
        var current = root;
        foreach (var seg in sourcePath.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            try
            {
                current = Expression.PropertyOrField(current, seg);
            }
            catch
            {
                return null; // جزء غير موجود
            }
        }
        return current;
    }

    // تحويل آمن بين الأنواع وقت بناء الـ Expression (optional)
    private static Expression EnsureAssignable(Expression valueExpr, Type destinationType)
    {
        var srcType = valueExpr.Type;

        // نفس النوع أو قابل للإسناد مباشرةً
        if (destinationType.IsAssignableFrom(srcType))
            return valueExpr;

        // Nullable<T> الوجهة
        if (Nullable.GetUnderlyingType(destinationType) is Type destInner &&
            (destInner.IsAssignableFrom(srcType) || CanConvert(srcType, destInner)))
        {
            // نحاول التحويل للنوع الداخلي ثم نرفع لـ Nullable
            var converted = TryConvert(valueExpr, destInner);
            return Expression.Convert(converted, destinationType);
        }

        // تحويل بسيط (مثلاً int → decimal، أو string → enum via Convert قد لا يُترجم بالكامل في SQL)
        if (CanConvert(srcType, destinationType))
        {
            return TryConvert(valueExpr, destinationType);
        }

        // لو مش قابل للتحويل نرجّع القيمة كما هي (قد يفشل وقت الترجمة لو غير متوافق)
        return valueExpr;
    }

    private static bool CanConvert(Type from, Type to)
    {
        try
        {
            // محاولة عامة لاختبار إمكانية التحويل
            _ = Expression.Convert(Expression.Default(from), to);
            return true;
        }
        catch { return false; }
    }

    private static Expression TryConvert(Expression expr, Type destType)
    {
        try { return Expression.Convert(expr, destType); }
        catch { return expr; }
    }

    /// <summary>
    /// API الرئيسي: يبني السلكتور
    /// </summary>
    public static Expression<Func<TEntity, TModel>> BuildSelector<TEntity, TModel>(
        IEnumerable<string> columnSpecs,
        IEnumerable<string>? allowedSourcePaths = null,   // Whitelist اختيارية لمسارات المصدر (Root أو Navigations)
        IEnumerable<string>? allowedDestProps = null      // Whitelist اختيارية لخصائص الـ TModel
    )
    {
        if (columnSpecs is null) throw new ArgumentNullException(nameof(columnSpecs));

        var srcParam = Expression.Parameter(typeof(TEntity), "x");
        var bindings = new List<MemberBinding>();

        var destPropMap = GetPropertyMapCached(typeof(TModel));

        // إعداد الـ White-lists
        HashSet<string>? allowedSrcSet = null;
        if (allowedSourcePaths != null)
            allowedSrcSet = new HashSet<string>(allowedSourcePaths, StringComparer.OrdinalIgnoreCase);

        HashSet<string>? allowedDestSet = null;
        if (allowedDestProps != null)
            allowedDestSet = new HashSet<string>(allowedDestProps, StringComparer.OrdinalIgnoreCase);

        foreach (var raw in columnSpecs)
        {
            var (sourcePath, destName) = ParseColumnSpec(raw);
            if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(destName))
                continue;

            // تحقق من whitelist (المصدر)
            if (allowedSrcSet != null && !allowedSrcSet.Contains(sourcePath))
                continue;

            // ابحث عن خاصية الوجهة في TModel
            if (!destPropMap.TryGetValue(destName, out var destProp) || !destProp.CanWrite)
                continue;

            // تحقق من whitelist (الوجهة)
            if (allowedDestSet != null && !allowedDestSet.Contains(destName))
                continue;

            // ابني MemberAccess من x عبر الـ path (يدعم الجذر/الـ Navigations)
            var valueExpr = BuildMemberAccess(srcParam, sourcePath);
            if (valueExpr == null) continue;

            // تأكد من قابلية التحويل/الإسناد لنوع الوجهة
            var assignedExpr = EnsureAssignable(valueExpr, destProp.PropertyType);

            // Bind:  d => new TModel { Dest = x.Nav.Prop }
            bindings.Add(Expression.Bind(destProp, assignedExpr));
        }

        // لو مفيش أي binding صالح → اسقط إلى Bind بسيط (Id لو موجود) لتفادي Select فارغ
        if (bindings.Count == 0)
        {
            if (destPropMap.TryGetValue("Id", out var destId))
            {
                var tryId = BuildMemberAccess(srcParam, "Id");
                if (tryId != null)
                {
                    bindings.Add(Expression.Bind(destId, EnsureAssignable(tryId, destId.PropertyType)));
                }
            }

            // لو ما زال صفر، رجّع New فقط (هيجيب صفوف فارغة من الخصائص)
            if (bindings.Count == 0)
            {
                var emptyBody = Expression.MemberInit(Expression.New(typeof(TModel)));
                return Expression.Lambda<Func<TEntity, TModel>>(emptyBody, srcParam);
            }
        }

        var body = Expression.MemberInit(Expression.New(typeof(TModel)), bindings);
        return Expression.Lambda<Func<TEntity, TModel>>(body, srcParam);
    }
}
#region Example Usage
/*
var selector = DynamicSelectExtensions.BuildSelector<User, UserVm>(
    new[] { "Id", "FullName as name", "Department.Name:departmentName" },
    allowedSourcePaths: new[] { "Id", "FullName", "Department.Name" },
    allowedDestProps:    new[] { "Id", "name", "departmentName" });

var list = await db.Users.AsNoTracking().Select(selector).ToListAsync();
*/
#endregion
