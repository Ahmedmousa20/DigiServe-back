//using System.Collections;
//using System.Collections.Concurrent;
//using System.Globalization;
//using System.Linq.Expressions;
//using System.Reflection;
//using core.Models.SharedModels.Requests.PagedRequest;
//using core.Models.SharedModels.Response.GetPagedResult;
//using Microsoft.EntityFrameworkCore;

//namespace services.Extensions;
//public static class QueryableExtensions
//{



//    // يبني dict من navigation object (واحد child)
//    // وفيه بس الأعمدة اللي الـ frontend طالبها في selectColumns
//    //
//    private static Dictionary<string, object?> ShapeSingleObject(
//        object obj,
//        HashSet<string> wantedCols)
//    {
//        var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

//        var propMap = GetPropertyMap(obj.GetType());

//        foreach (var col in wantedCols)
//        {
//            if (!propMap.TryGetValue(col, out var p))
//                continue;

//            var value = p.GetValue(obj);
//            dict[col] = NormalizeValue(value);
//        }

//        return dict;
//    }

//    //
//    // بيبني الـ includeMap بشكل آمن
//    // "Department" -> HashSet("Id","Name")
//    // بيتأكد (لو عندك whitelist) ان الأعمدة requested جوه الـ nav مسموحة
//    //
//    private static Dictionary<string, HashSet<string>> BuildSafeIncludeMap(
//        List<IncludeSpec>? includesSpec,
//        IDictionary<string, IEnumerable<string>>? allowedIncludeColumns)
//    {
//        var finalMap = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

//        if (includesSpec == null || includesSpec.Count == 0)
//            return finalMap;

//        foreach (var inc in includesSpec)
//        {
//            if (string.IsNullOrWhiteSpace(inc.Table))
//                continue;

//            var navName = inc.Table.Trim();

//            var requestedCols = (inc.SelectColumns ?? new List<string>())
//                .Where(c => !string.IsNullOrWhiteSpace(c))
//                .Distinct(StringComparer.OrdinalIgnoreCase)
//                .ToList();

//            if (requestedCols.Count == 0)
//                continue;

//            // لو مفيش whitelist للـ includes → خد زي ما هما
//            if (allowedIncludeColumns == null)
//            {
//                finalMap[navName] = new HashSet<string>(requestedCols, StringComparer.OrdinalIgnoreCase);
//                continue;
//            }

//            // لو فيه whitelist:
//            if (!allowedIncludeColumns.TryGetValue(navName, out var allowedColsForNav))
//                continue;

//            var allowedSetForNav = new HashSet<string>(allowedColsForNav, StringComparer.OrdinalIgnoreCase);

//            var safeCols = requestedCols
//                .Where(rc => allowedSetForNav.Contains(rc))
//                .ToList();

//            if (safeCols.Count == 0)
//                continue;

//            finalMap[navName] = new HashSet<string>(safeCols, StringComparer.OrdinalIgnoreCase);
//        }

//        return finalMap;
//    }

//    //
//    // بنعمل كاش خفيف: map من اسم الـ prop → PropertyInfo
//    //
//    private static Dictionary<string, PropertyInfo> GetPropertyMap(Type t)
//    {
//        return t
//            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
//            .Where(p => p.CanRead)
//            .ToDictionary(
//                p => p.Name,
//                p => p,
//                StringComparer.OrdinalIgnoreCase
//            );
//    }

//    //
//    // دي اللي بتختار "كل data" لو defaultRootColumns = null والـ frontend ما حددش select
//    //
//    private static List<string> GetAllReadableScalarPropertyNames(Type t)
//    {
//        var props = t
//            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
//            .Where(p => p.CanRead)
//            .Select(p => p.Name)
//            .ToList();

//        // مفيش exclusion هنا.
//        // لو حابب تستبعد navigations (complex types / collections)
//        // ممكن تعمل فلتر إضافي بناءً على النوع.
//        //
//        // لو عايز "كل الـ data بدون الـ relations الكبيرة"
//        // نقدر نفلتر ونخلي بس الـ scalar types:
//        //
//        // return t
//        //   .GetProperties(...)
//        //   .Where(p => p.CanRead && IsScalarLike(p.PropertyType))
//        //   .Select(p => p.Name)
//        //   .ToList();

//        return props;
//    }

//    // normalize output قبل ما نحطه في الـ Dictionary
//    private static object? NormalizeValue(object? value)
//    {
//        if (value == null)
//            return null;

//        if (value is DateOnly d)
//        {
//            return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
//        }

//        if (value is DateTime dt)
//        {
//            return dt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
//        }

//        // byte[] → لو عايز تحوله Base64 manually:
//        // if (value is byte[] bytes) return Convert.ToBase64String(bytes);

//        return value;
//    }

//    private static bool IsEnumerableButNotString(object obj)
//    {
//        if (obj is string) return false;
//        return obj is IEnumerable;
//    }

//    // لو في المستقبل عايز تستخدم فلتر scalar فقط:
//    private static bool IsScalarLike(Type t)
//    {
//        t = Nullable.GetUnderlyingType(t) ?? t;

//        if (t.IsPrimitive) return true;                // int, bool, etc.
//        if (t == typeof(string)) return true;
//        if (t == typeof(decimal)) return true;
//        if (t == typeof(DateTime)) return true;
//        if (t == typeof(DateOnly)) return true;
//        if (t == typeof(Guid)) return true;
//        if (t.IsEnum) return true;

//        return false;
//    }
//    public static IQueryable<T> ApplyIncludes<T>(
//          this IQueryable<T> source,
//          IEnumerable<IncludeSpec>? includes,
//          IEnumerable<string>? allowedIncludes = null)
//          where T : class
//    {
//        if (includes == null)
//            return source;

//        // هنجمع أسماء الـ navigations المطلوبة من الـ frontend
//        // ex: ["Department", "JobTitle"]
//        var requestedNavs = includes
//            .Where(i => !string.IsNullOrWhiteSpace(i.Table))
//            .Select(i => i.Table!.Trim())
//            .Distinct(StringComparer.OrdinalIgnoreCase)
//            .ToList();

//        if (requestedNavs.Count == 0)
//            return source;

//        // لو في whitelist (allowedIncludes)، صفّي عليها
//        if (allowedIncludes != null)
//        {
//            var allowedSet = new HashSet<string>(allowedIncludes, StringComparer.OrdinalIgnoreCase);

//            requestedNavs = requestedNavs
//                .Where(nav => allowedSet.Contains(nav))
//                .ToList();

//            if (requestedNavs.Count == 0)
//                return source;
//        }

//        // طبّق الـ Include لكل nav اسمها مضبوط  
//        foreach (var nav in requestedNavs)
//        {
//            if (string.IsNullOrWhiteSpace(nav))
//                continue;

//            try
//            {
//                // EF Core string Include
//                source = source.Include(nav);
//            }
//            catch
//            {
//                // لو nav مش valid property (اسم غلط أو مش navigation)
//                // بنسكت وما نكسرش الكويري
//            }
//        }

//        return source;
//    }

//    // =========================================
//    // Dynamic Global Search (OR across requested columns)
//    // =========================================
//    //public static IQueryable<T> ApplyDynamicSearch<T>(
//    //    this IQueryable<T> query,
//    //    GlobalSearchSpec? spec,
//    //    IEnumerable<string>? allowedColumns = null)
//    //{
//    //    if (spec == null ||
//    //        string.IsNullOrWhiteSpace(spec.Value) ||
//    //        spec.Columns == null ||
//    //        spec.Columns.Count == 0)
//    //    {
//    //        return query;
//    //    }

//    //    // أمان بسيط: لو جبت allowedColumns من الـ handler، صفّي الأعمدة بناءً عليه
//    //    IEnumerable<string> cols = spec.Columns;
//    //    if (allowedColumns != null)
//    //    {
//    //        var allowedSet = new HashSet<string>(allowedColumns, StringComparer.OrdinalIgnoreCase);
//    //        cols = cols.Where(c => allowedSet.Contains(c));
//    //    }

//    //    var colList = cols.ToList();
//    //    if (colList.Count == 0)
//    //        return query;

//    //    var param = Expression.Parameter(typeof(T), "x");
//    //    Expression? orBody = null;

//    //    var searchValueLower = spec.Value.ToLower();
//    //    var searchValueExpr = Expression.Constant(searchValueLower);

//    //    foreach (var colName in colList)
//    //    {
//    //        MemberExpression propExpr;
//    //        try
//    //        {
//    //            propExpr = Expression.PropertyOrField(param, colName);
//    //        }
//    //        catch
//    //        {
//    //            // العمود مش موجود في الـ entity → تجاهله
//    //            continue;
//    //        }

//    //        if (propExpr.Type != typeof(string))
//    //        {
//    //            // مش نصي → مش هنبحث فيه بـ contains
//    //            continue;
//    //        }

//    //        // (x.Col ?? "")
//    //        var coalesce = Expression.Coalesce(propExpr, Expression.Constant(""));

//    //        // .ToLower()
//    //        var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
//    //        var loweredLeft = Expression.Call(coalesce, toLowerMethod);

//    //        // loweredLeft.Contains(searchValueLower)
//    //        var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
//    //        var containsCall = Expression.Call(loweredLeft, containsMethod, searchValueExpr);

//    //        // build OR across columns
//    //        orBody = orBody == null ? containsCall : Expression.OrElse(orBody, containsCall);
//    //    }

//    //    if (orBody == null)
//    //        return query;

//    //    var lambda = Expression.Lambda<Func<T, bool>>(orBody, param);
//    //    return query.Where(lambda);
//    //}
//    public static IQueryable<T> ApplyDynamicSearch<T>(
//     this IQueryable<T> q,
//     GlobalSearchSpec? spec,
//     IEnumerable<string>? allowedColumns = null)
//    {
//        if (spec?.Value is null || spec.Value.Trim().Length == 0 || spec.Columns is null || spec.Columns.Count == 0)
//            return q;

//        var cols = (allowedColumns is null
//                ? spec.Columns
//                : spec.Columns.Where(c => allowedColumns.Contains(c, StringComparer.OrdinalIgnoreCase)))
//            .Where(c => !string.IsNullOrWhiteSpace(c))
//            .Select(c => c.Trim())
//            .Distinct(StringComparer.OrdinalIgnoreCase)
//            .ToList();

//        if (cols.Count == 0) return q;

//        // اختياري: Limit + Escape
//        static string EscapeLike(string s) => s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
//        var termRaw = spec.Value.Trim();
//        if (termRaw.Length > 200) termRaw = termRaw[..200];
//        var term = EscapeLike(termRaw);
//        var patternExpr = Expression.Constant($"%{term}%");

//        var param = Expression.Parameter(typeof(T), "x");
//        Expression? orBody = null;

//        var likeMethod = typeof(DbFunctionsExtensions).GetMethod(
//            nameof(DbFunctionsExtensions.Like),
//            new[] { typeof(DbFunctions), typeof(string), typeof(string) })!;

//        // لو هتستخدم Collation:
//        // var collateMethod = typeof(DbFunctionsExtensions).GetMethod(
//        //     nameof(DbFunctionsExtensions.Collate),
//        //     new[] { typeof(DbFunctions), typeof(string), typeof(string) })!;
//        // var collationName = Expression.Constant("Arabic_CI_AI");

//        foreach (var col in cols)
//        {
//            MemberExpression prop;
//            try { prop = Expression.PropertyOrField(param, col); }
//            catch { continue; }
//            if (prop.Type != typeof(string)) continue;

//            var coalesce = Expression.Coalesce(prop, Expression.Constant(""));

//            // بدون Collation:
//            var call = Expression.Call(likeMethod, Expression.Constant(EF.Functions), coalesce, patternExpr);

//            // مع Collation:
//            // var collated = Expression.Call(collateMethod, Expression.Constant(EF.Functions), coalesce, collationName);
//            // var call = Expression.Call(likeMethod, Expression.Constant(EF.Functions), collated, patternExpr);

//            orBody = orBody is null ? call : Expression.OrElse(orBody, call);
//        }

//        if (orBody is null) return q;

//        var lambda = Expression.Lambda<Func<T, bool>>(orBody, param);
//        return q.Where(lambda);
//    }


//    // =========================================
//    // Entry point: Filters + RangeFilters
//    // =========================================
//    public static IQueryable<T> ApplyAllFilters<T>(
//        this IQueryable<T> source,
//        IEnumerable<FilterRule>? filters,
//        IEnumerable<RangeFilterRule>? rangeFilters,
//        IEnumerable<string>? allowedFields = null)
//    {
//        filters ??= Enumerable.Empty<FilterRule>();
//        rangeFilters ??= Enumerable.Empty<RangeFilterRule>();

//        // أمان بسيط برضه هنا
//        if (allowedFields != null)
//        {
//            var allowedSet = new HashSet<string>(allowedFields, StringComparer.OrdinalIgnoreCase);
//            filters = filters.Where(f => allowedSet.Contains(f.Field));
//            rangeFilters = rangeFilters.Where(r => allowedSet.Contains(r.Field));
//        }

//        foreach (var f in filters)
//        {
//            source = source.ApplySingleFilter(f);
//        }

//        foreach (var rf in rangeFilters)
//        {
//            source = source.ApplyRangeFilter(rf);
//        }

//        return source;
//    }

//    // =========================================
//    // فلتر واحد (قيمة واحدة)
//    // =========================================
//    private static IQueryable<T> ApplySingleFilter<T>(
//        this IQueryable<T> source,
//        FilterRule rule)
//    {
//        var param = Expression.Parameter(typeof(T), "x");

//        MemberExpression prop;
//        try
//        {
//            prop = Expression.PropertyOrField(param, rule.Field);
//        }
//        catch
//        {
//            // الفيلد مش موجود أصلاً
//            return source;
//        }

//        var propClrType = prop.Type;
//        var targetType = Nullable.GetUnderlyingType(propClrType) ?? propClrType;

//        // handle isNull / isNotNull (no value)
//        if (rule.Operator.Equals("isNull", StringComparison.OrdinalIgnoreCase))
//        {
//            var bodyNull = Expression.Equal(prop, Expression.Constant(null, propClrType));
//            var lambdaNull = Expression.Lambda<Func<T, bool>>(bodyNull, param);
//            return source.Where(lambdaNull);
//        }

//        if (rule.Operator.Equals("isNotNull", StringComparison.OrdinalIgnoreCase))
//        {
//            var bodyNotNull = Expression.NotEqual(prop, Expression.Constant(null, propClrType));
//            var lambdaNotNull = Expression.Lambda<Func<T, bool>>(bodyNotNull, param);
//            return source.Where(lambdaNotNull);
//        }

//        // handle in / notIn
//        if (rule.Operator.Equals("in", StringComparison.OrdinalIgnoreCase) ||
//            rule.Operator.Equals("notIn", StringComparison.OrdinalIgnoreCase))
//        {
//            if (string.IsNullOrWhiteSpace(rule.Value))
//                return source;

//            // split "1,2,3"
//            var rawValues = rule.Value
//                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

//            // مثال:
//            // prop.Type ممكن يكون int? (Nullable<int>) أو int
//            // targetType = underlying type (int)
//            // ولازم نبني الليست بنوع prop.Type مش بس targetType
//            var elementClrType = prop.Type; // مهم جدًا (ممكن يكون Nullable<int>)

//            // نحضّر List<elementClrType> ديناميكي
//            var listType = typeof(List<>).MakeGenericType(elementClrType);
//            var list = (IList)Activator.CreateInstance(listType)!;

//            foreach (var v in rawValues)
//            {
//                // هنحاول نعمل parsing للـ raw string (زي "5") لنوع الـ targetType الحقيقي
//                if (!TryConvertToTargetType(v, targetType, out var parsedObj) || parsedObj == null)
//                    continue;

//                object? finalValObj = parsedObj;

//                // لو prop.Type هو Nullable<int> واحنا معنا int بس,
//                // ده عادي، لأن boxing int في object بيتوافق مع int? عند الـ Expression.Constant/Compile.
//                // لكن لو العكس (prop.Type = int و parsedObj = null) هنعديها لاننا فلترناه فوق.

//                // لو prop.Type != targetType (مثلاً prop.Type = int? و targetType = int)
//                // نحاول نعمل Convert.ChangeType تاني لكن على الـ prop.Type
//                var propUnderlying = Nullable.GetUnderlyingType(prop.Type);
//                if (propUnderlying != null)
//                {
//                    // prop.Type = Nullable<T>, parsedObj حالياً T
//                    // مفيش حاجة نعملها فعلاً، finalValObj جاهز
//                }
//                else
//                {
//                    // prop.Type مش nullable
//                    // لازم نتأكد إن النوع مطابق
//                    finalValObj = Convert.ChangeType(parsedObj, prop.Type, CultureInfo.InvariantCulture);
//                }

//                list.Add(finalValObj);
//            }

//            if (list.Count == 0)
//                return source;

//            // الآن عندنا list نوعها List<prop.Type>
//            // نحتاج نستدعي Enumerable.Contains<prop.Type>(list, x.Field)

//            var containsGeneric = typeof(Enumerable)
//                .GetMethods()
//                .First(m => m.Name == "Contains" && m.GetParameters().Length == 2)
//                .MakeGenericMethod(elementClrType);

//            // NOTE:
//            // لازم ال Constant ياخد النوع الحقيقي runtime للـ list (زي List<int?>)
//            var listConstExpr = Expression.Constant(list, listType);

//            var containsCall = Expression.Call(
//                null,
//                containsGeneric,
//                listConstExpr,
//                prop
//            );

//            Expression finalBody = rule.Operator.Equals("notIn", StringComparison.OrdinalIgnoreCase)
//                ? Expression.Not(containsCall)
//                : containsCall;

//            var lambdaIn = Expression.Lambda<Func<T, bool>>(finalBody, param);
//            return source.Where(lambdaIn);
//        }


//        // باقي operators اللي ليها single value
//        if (!TryConvertToTargetType(rule.Value, targetType, out var typedValue) || typedValue == null)
//        {
//            // value مش قابلة للتحويل لنوع العمود
//            return source;
//        }

//        var constant = Expression.Constant(typedValue, propClrType);

//        Expression? body = rule.Operator switch
//        {
//            "=" or "==" => Expression.Equal(prop, constant),

//            "!=" or "<>" => Expression.NotEqual(prop, constant),

//            ">" => IsComparableType(targetType)
//                    ? Expression.GreaterThan(prop, constant)
//                    : null,

//            ">=" => IsComparableType(targetType)
//                    ? Expression.GreaterThanOrEqual(prop, constant)
//                    : null,

//            "<" => IsComparableType(targetType)
//                    ? Expression.LessThan(prop, constant)
//                    : null,

//            "<=" => IsComparableType(targetType)
//                    ? Expression.LessThanOrEqual(prop, constant)
//                    : null,

//            "contains" or "startsWith" or "endsWith" =>
//                BuildStringMatchExpression(prop, rule.Operator, rule.Value ?? ""),

//            _ => null
//        };

//        if (body is null)
//        {
//            // operator مش مدعوم أو مش مناسب للنوع
//            return source;
//        }

//        var lambda = Expression.Lambda<Func<T, bool>>(body, param);
//        return source.Where(lambda);
//    }

//    private static Expression? BuildStringMatchExpression(
//        Expression prop,
//        string op,
//        string rawValue)
//    {
//        if (prop.Type != typeof(string))
//            return null;

//        // (x.Field ?? "")
//        var safeProp = Expression.Coalesce(prop, Expression.Constant(""));

//        // .ToLower()
//        var toLower = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
//        var loweredLeft = Expression.Call(safeProp, toLower);

//        var loweredRight = Expression.Constant(rawValue.ToLower());

//        MethodInfo stringMethod = op switch
//        {
//            "contains" => typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!,
//            "startsWith" => typeof(string).GetMethod(nameof(string.StartsWith), new[] { typeof(string) })!,
//            "endsWith" => typeof(string).GetMethod(nameof(string.EndsWith), new[] { typeof(string) })!,
//            _ => throw new InvalidOperationException("Unsupported string operator")
//        };

//        return Expression.Call(loweredLeft, stringMethod, loweredRight);
//    }

//    // =========================================
//    // Range filter (>= From && <= To)
//    // =========================================
//    private static IQueryable<T> ApplyRangeFilter<T>(
//        this IQueryable<T> source,
//        RangeFilterRule rule)
//    {
//        var param = Expression.Parameter(typeof(T), "x");

//        MemberExpression prop;
//        try
//        {
//            prop = Expression.PropertyOrField(param, rule.Field);
//        }
//        catch
//        {
//            return source;
//        }

//        var propClrType = prop.Type;
//        var targetType = Nullable.GetUnderlyingType(propClrType) ?? propClrType;

//        // from => >=
//        if (!string.IsNullOrWhiteSpace(rule.From))
//        {
//            if (TryConvertToTargetType(rule.From, targetType, out var fromVal) &&
//                fromVal != null &&
//                IsComparableType(targetType))
//            {
//                var fromConst = Expression.Constant(fromVal, propClrType);
//                var ge = Expression.GreaterThanOrEqual(prop, fromConst);
//                var geLambda = Expression.Lambda<Func<T, bool>>(ge, param);
//                source = source.Where(geLambda);
//            }
//        }

//        // to => <=
//        if (!string.IsNullOrWhiteSpace(rule.To))
//        {
//            if (TryConvertToTargetType(rule.To, targetType, out var toVal) &&
//                toVal != null &&
//                IsComparableType(targetType))
//            {
//                var toConst = Expression.Constant(toVal, propClrType);
//                var le = Expression.LessThanOrEqual(prop, toConst);
//                var leLambda = Expression.Lambda<Func<T, bool>>(le, param);
//                source = source.Where(leLambda);
//            }
//        }

//        return source;
//    }
//    public static IQueryable<T> ApplySort<T>(
//    this IQueryable<T> source,
//    SortSpec? sort,
//    IEnumerable<string>? allowedSortFields = null)
//    {
//        // مفيش sort مطلوب؟ سيبه زي ما هو
//        if (sort == null || string.IsNullOrWhiteSpace(sort.Field))
//            return source;

//        // whitelist لحماية الأعمدة
//        if (allowedSortFields != null)
//        {
//            var allowed = new HashSet<string>(allowedSortFields, StringComparer.OrdinalIgnoreCase);
//            if (!allowed.Contains(sort.Field))
//                return source;
//        }

//        // بنبني x => x.<Field>
//        var param = Expression.Parameter(typeof(T), "x");

//        MemberExpression prop;
//        try
//        {
//            prop = Expression.PropertyOrField(param, sort.Field);
//        }
//        catch
//        {
//            // العميل حاول يعمل sort على عمود مش موجود -> نتجاهل بدل ما نكسر
//            return source;
//        }

//        var lambda = Expression.Lambda(prop, param);

//        bool desc = string.Equals(sort.Dir, "desc", StringComparison.OrdinalIgnoreCase);

//        var methodName = !desc ? "OrderBy" : "OrderByDescending";

//        // هنجيب الميثود المناسب من System.Linq.Queryable<OrderBy|OrderByDescending>
//        // بنختار النسخة اللي بتاخد (IQueryable<T>, Expression<Func<T, TKey>>)
//        var methodInfo = typeof(Queryable)
//            .GetMethods()
//            .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
//            .Single()
//            .MakeGenericMethod(typeof(T), prop.Type);

//        var ordered = methodInfo.Invoke(null, new object[] { source, lambda });
//        return (IQueryable<T>)ordered!;
//    }


//    // =========================================
//    // Paging helpers
//    // =========================================
//    public static async Task<PagedResult<T>> ToPagedAsync<T>(
//        this IQueryable<T> q,
//        int page,
//        int pageSize,
//        CancellationToken ct = default)
//    {
//        if (page <= 0) page = 1;
//        if (pageSize <= 0) pageSize = 20;

//        var total = await q.CountAsync(ct);

//        var items = await q
//            .Skip((page - 1) * pageSize)
//            .Take(pageSize)
//            .ToListAsync(ct);

//        return new PagedResult<T>
//        {
//            Items = items,
//            Total = total,
//            Page = page,
//            PageSize = pageSize
//        };
//    }

//    public static async Task<PagedResult<TOut>> ToPagedAsync<T, TOut>(
//        this IQueryable<T> q,
//        int page,
//        int pageSize,
//        Expression<Func<T, TOut>> selector,
//        CancellationToken ct = default)
//    {
//        if (page <= 0) page = 1;
//        if (pageSize <= 0) pageSize = 20;

//        var total = await q.CountAsync(ct);

//        var items = await q
//            .Skip((page - 1) * pageSize)
//            .Take(pageSize)
//            .Select(selector)
//            .ToListAsync(ct);

//        return new PagedResult<TOut>
//        {
//            Items = items,
//            Total = total,
//            Page = page,
//            PageSize = pageSize
//        };
//    }

//    // =========================================
//    // Helpers
//    // =========================================
//    private static object? ChangeTypeSafeForModel(object? value, Type targetType)
//    {
//        if (value == null) return null;

//        var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

//        // نفس اللي بتعمله ChangeTypeSafe تقريباً لكن بدون enum/list logic الزائد
//        if (underlying.IsEnum && value is string s)
//        {
//            if (Enum.TryParse(underlying, s, true, out var parsedEnum))
//                return parsedEnum;
//        }

//        if (underlying == typeof(Guid))
//        {
//            if (value is Guid g) return g;
//            if (value is string sguid && Guid.TryParse(sguid, out var parsedGuid))
//                return parsedGuid;
//        }

//        try
//        {
//            return Convert.ChangeType(value, underlying, CultureInfo.InvariantCulture);
//        }
//        catch
//        {
//            // fallback: سيب القيمة زي ما هي لو الأنواع متوافقة أصلاً
//            if (underlying.IsAssignableFrom(value.GetType()))
//                return value;

//            return null;
//        }
//    }

//    private static bool IsComparableType(Type t)
//    {
//        // أنواع ينفع نقارنها بـ > و <
//        if (t == typeof(int) ||
//            t == typeof(long) ||
//            t == typeof(short) ||
//            t == typeof(decimal) ||
//            t == typeof(double) ||
//            t == typeof(float) ||
//            t == typeof(DateTime) ||
//            t == typeof(DateOnly))
//        {
//            return true;
//        }

//        return false;
//    }

//    private static bool TryConvertToTargetType(
//        string? raw,
//        Type targetType,
//        out object? result)
//    {
//        result = null;

//        if (string.IsNullOrWhiteSpace(raw))
//            return false;

//        // DateOnly
//        if (targetType == typeof(DateOnly))
//        {
//            // نحاول parse بصيغة ثابتة
//            if (DateOnly.TryParseExact(
//                    raw,
//                    "yyyy-MM-dd",
//                    CultureInfo.InvariantCulture,
//                    DateTimeStyles.None,
//                    out var dExact))
//            {
//                result = dExact;
//                return true;
//            }

//            // fallback مرن
//            if (DateOnly.TryParse(raw, out var dLoose))
//            {
//                result = dLoose;
//                return true;
//            }

//            return false;
//        }

//        // DateTime
//        if (targetType == typeof(DateTime))
//        {
//            if (DateTime.TryParse(
//                    raw,
//                    CultureInfo.InvariantCulture,
//                    DateTimeStyles.AssumeLocal,
//                    out var dt))
//            {
//                result = dt;
//                return true;
//            }
//            return false;
//        }

//        // أرقام / bool / إلخ
//        try
//        {
//            result = Convert.ChangeType(raw, targetType, CultureInfo.InvariantCulture);
//            return true;
//        }
//        catch
//        {
//            return false;
//        }
//    }

//}


//public static class DynamicSelectExtensions
//{
//    // كاش لخرائط الخصائص لتقليل Reflection
//    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> _propMapCache = new(
//        concurrencyLevel: Environment.ProcessorCount, capacity: 64
//    );

//    private static Dictionary<string, PropertyInfo> GetPropertyMapCached(Type t)
//    {
//        return _propMapCache.GetOrAdd(t, static tt =>
//            tt.GetProperties(BindingFlags.Instance | BindingFlags.Public)
//              .Where(p => p.CanRead)
//              .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase)
//        );
//    }

//    // Parse بند واحد من select: "Nav.Prop as Alias" | "Nav.Prop:Alias" | "Prop"
//    private static (string SourcePath, string DestName) ParseColumnSpec(string raw)
//    {
//        raw = raw.Trim();
//        if (string.IsNullOrEmpty(raw)) return ("", "");

//        // ادعم "as" أو ":" كـ alias separator
//        var lower = raw.ToLowerInvariant();
//        int asIdx = lower.IndexOf(" as ");
//        if (asIdx >= 0)
//        {
//            var left = raw[..asIdx].Trim();
//            var right = raw[(asIdx + 4)..].Trim();
//            return (left, right);
//        }

//        var colonIdx = raw.IndexOf(':');
//        if (colonIdx >= 0)
//        {
//            var left = raw[..colonIdx].Trim();
//            var right = raw[(colonIdx + 1)..].Trim();
//            return (left, right);
//        }

//        // بدون alias → اسم الهدف = آخر جزء من المسار
//        var parts = raw.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
//        var dest = parts[^1];
//        return (raw, dest);
//    }

//    // يبني MemberExpression لمسار "A.B.C" بدءًا من x
//    private static Expression? BuildMemberAccess(Expression root, string sourcePath)
//    {
//        var current = root;
//        foreach (var seg in sourcePath.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
//        {
//            // حاول Property أو Field
//            try
//            {
//                current = Expression.PropertyOrField(current, seg);
//            }
//            catch
//            {
//                return null; // جزء غير موجود
//            }
//        }
//        return current;
//    }

//    // تحويل آمن بين الأنواع وقت بناء الـ Expression (optional)
//    private static Expression EnsureAssignable(Expression valueExpr, Type destinationType)
//    {
//        var destUnderlying = Nullable.GetUnderlyingType(destinationType) ?? destinationType;
//        var srcType = valueExpr.Type;

//        // نفس النوع أو قابل للإسناد
//        if (destinationType.IsAssignableFrom(srcType))
//            return valueExpr;

//        // Nullable<T> الوجهة
//        if (Nullable.GetUnderlyingType(destinationType) is Type destInner && destInner.IsAssignableFrom(srcType))
//            return Expression.Convert(valueExpr, destinationType);

//        // تحويل بسيط (مثلاً int → decimal)
//        try
//        {
//            return Expression.Convert(valueExpr, destinationType);
//        }
//        catch
//        {
//            // آخر حل: لو مش قابل للتحويل نسيبه كما هو (هيترفض عند Compile)
//            return valueExpr;
//        }
//    }
//    public static List<string> MergeSelectAndIncludesToColumnSpecs(
//        IEnumerable<string>? selectColumns,
//        List<IncludeSpec>? includes,
//        IDictionary<string, IEnumerable<string>>? allowedIncludeColumns = null,
//        IEnumerable<string>? allowedRootColumns = null
//    )
//    {
//        var result = new List<string>();

//        // 1) أعمدة الجذر كما هي
//        if (selectColumns != null)
//        {
//            var rootCols = selectColumns
//                .Where(s => !string.IsNullOrWhiteSpace(s))
//                .Select(s => s.Trim());

//            if (allowedRootColumns != null)
//            {
//                var allowedRoot = new HashSet<string>(allowedRootColumns, StringComparer.OrdinalIgnoreCase);
//                rootCols = rootCols.Where(c => allowedRoot.Contains(c));
//            }

//            result.AddRange(rootCols);
//        }

//        // 2) includes → dot-path مع alias متعشّق يساوي نفس المسار
//        if (includes != null)
//        {
//            foreach (var inc in includes)
//            {
//                if (string.IsNullOrWhiteSpace(inc.Table)) continue;
//                var nav = inc.Table.Trim();

//                IEnumerable<string> cols = (inc.SelectColumns ?? new List<string>())
//                    .Where(c => !string.IsNullOrWhiteSpace(c))
//                    .Select(c => c.Trim());

//                if (allowedIncludeColumns != null &&
//                    allowedIncludeColumns.TryGetValue(nav, out var allowedForNav))
//                {
//                    var allowedSet = new HashSet<string>(allowedForNav, StringComparer.OrdinalIgnoreCase);
//                    cols = cols.Where(c => allowedSet.Contains(c));
//                }

//                foreach (var col in cols)
//                {
//                    // alias متعشّق: "LookupType.TypeAr as LookupType.TypeAr"
//                    var path = $"{nav}.{col}";
//                    result.Add($"{path} as {path}");
//                }
//            }
//        }

//        return result
//            .Where(x => !string.IsNullOrWhiteSpace(x))
//            .Distinct(StringComparer.OrdinalIgnoreCase)
//            .ToList();
//    }


//    // الـ API الرئيسي: يبني السلكتور
//    public static Expression<Func<TEntity, TModel>> BuildSelector<TEntity, TModel>(
//     IEnumerable<string> columnSpecs,
//     IEnumerable<string>? allowedSourcePaths = null,
//     IEnumerable<string>? allowedDestProps = null
// )
//    {
//        if (columnSpecs is null) throw new ArgumentNullException(nameof(columnSpecs));

//        var srcParam = Expression.Parameter(typeof(TEntity), "x");
//        var rootBindings = new List<MemberBinding>();

//        var destPropMap = GetPropertyMapCached(typeof(TModel));

//        HashSet<string>? allowedSrcSet = allowedSourcePaths != null
//            ? new HashSet<string>(allowedSourcePaths, StringComparer.OrdinalIgnoreCase)
//            : null;

//        HashSet<string>? allowedDestSet = allowedDestProps != null
//            ? new HashSet<string>(allowedDestProps, StringComparer.OrdinalIgnoreCase)
//            : null;

//        // نجمع Bindings للأبناء: ParentProp -> List<MemberBinding> للأبناء
//        var nestedBindings = new Dictionary<PropertyInfo, List<MemberBinding>>();

//        // لتجنّب تكرار نفس خاصية الوجهة
//        var usedDestPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

//        foreach (var raw in columnSpecs)
//        {
//            var (sourcePath, destName) = ParseColumnSpec(raw);
//            if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(destName))
//                continue;

//            // whitelist للمصدر
//            if (allowedSrcSet != null && !allowedSrcSet.Contains(sourcePath))
//                continue;

//            // ابني MemberAccess من المصدر
//            var valueExpr = BuildMemberAccess(srcParam, sourcePath);
//            if (valueExpr == null) continue;

//            // ===== وجهة مسطّحة أم متعشّقة؟ =====
//            var destSegments = destName.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

//            // whitelist للوجهة: نطلب المطابقة على المسار الكامل (LookupType.TypeAr)
//            if (allowedDestSet != null && !allowedDestSet.Contains(destName))
//                continue;

//            // منع تكرار نفس الوجهة
//            if (!usedDestPaths.Add(destName))
//                continue;

//            if (destSegments.Length == 1)
//            {
//                // وجهة على الجذر
//                var propName = destSegments[0];
//                if (!destPropMap.TryGetValue(propName, out var destProp) || !destProp.CanWrite)
//                    continue;

//                var assignedExpr = EnsureAssignableNullSafe(valueExpr, destProp.PropertyType);
//                rootBindings.Add(Expression.Bind(destProp, assignedExpr));
//            }
//            else
//            {
//                // وجهة متعشّقة (Parent.Child[.GrandChild...])
//                // ندعم على الأقل مستوى واحد (Parent.Child). والكود التالي يدعم أكثر من مستوى لو عايز.
//                if (!TryBuildNestedBinding(typeof(TModel), destSegments, valueExpr, out var parentProp, out var childBinding))
//                    continue;

//                if (!nestedBindings.TryGetValue(parentProp, out var list))
//                {
//                    list = new List<MemberBinding>();
//                    nestedBindings[parentProp] = list;
//                }
//                list.Add(childBinding);
//            }
//        }

//        // ابني MemberInit للـ parents المتعشّقة
//        foreach (var kvp in nestedBindings)
//        {
//            var parentProp = kvp.Key;
//            var childBinds = kvp.Value;

//            // new ParentType { Child1 = ..., Child2 = ... }
//            var parentInit = Expression.MemberInit(Expression.New(parentProp.PropertyType), childBinds);

//            rootBindings.Add(Expression.Bind(parentProp, parentInit));
//        }

//        // Fallback لو مفيش أي binding
//        if (rootBindings.Count == 0)
//        {
//            var empty = Expression.MemberInit(Expression.New(typeof(TModel)));
//            return Expression.Lambda<Func<TEntity, TModel>>(empty, srcParam);
//        }

//        var body = Expression.MemberInit(Expression.New(typeof(TModel)), rootBindings);
//        return Expression.Lambda<Func<TEntity, TModel>>(body, srcParam);
//    }
//    private static bool TryBuildNestedBinding(
//    Type modelType,
//    string[] destSegments,
//    Expression valueExpr,
//    out PropertyInfo parentProp,
//    out MemberAssignment childBinding)
//    {
//        // مثال: destSegments = ["LookupType","TypeAr"]
//        // parent = LookupType (Property على TModel)
//        // child  = TypeAr    (Property على نوع LookupTypeModel)

//        parentProp = null!;
//        childBinding = null!;

//        // امشِ على السلسلة للعثور على الـ parent الأخير و child النهائي
//        Type currentType = modelType;
//        PropertyInfo? currentParentProp = null;
//        Dictionary<string, PropertyInfo> currentMap = GetPropertyMapCached(currentType);

//        for (int i = 0; i < destSegments.Length - 1; i++)
//        {
//            var seg = destSegments[i];
//            if (!currentMap.TryGetValue(seg, out var p) || !p.CanWrite)
//                return false;

//            currentParentProp = p;
//            currentType = p.PropertyType;
//            currentMap = GetPropertyMapCached(currentType);
//        }

//        if (currentParentProp == null)
//            return false;

//        parentProp = currentParentProp;

//        var childName = destSegments[^1];
//        if (!currentMap.TryGetValue(childName, out var childProp) || !childProp.CanWrite)
//            return false;

//        var assigned = EnsureAssignableNullSafe(valueExpr, childProp.PropertyType);
//        childBinding = Expression.Bind(childProp, assigned);
//        return true;
//    }

//    private static Expression EnsureAssignableNullSafe(Expression valueExpr, Type destType)
//    {
//        if (destType.IsAssignableFrom(valueExpr.Type))
//            return valueExpr;

//        var destUnderlying = Nullable.GetUnderlyingType(destType) ?? destType;

//        // لو القيمة Nullable والوجهة non-nullable → Coalesce(Default)
//        if (Nullable.GetUnderlyingType(valueExpr.Type) != null && Nullable.GetUnderlyingType(destType) == null)
//        {
//            var def = Expression.Default(destUnderlying);
//            var coalesced = Expression.Coalesce(valueExpr, def);
//            return destUnderlying == destType ? coalesced : Expression.Convert(coalesced, destType);
//        }

//        try { return Expression.Convert(valueExpr, destType); }
//        catch
//        {
//            try { return Expression.Convert(valueExpr, destUnderlying); }
//            catch { return valueExpr; }
//        }
//    }

//}

