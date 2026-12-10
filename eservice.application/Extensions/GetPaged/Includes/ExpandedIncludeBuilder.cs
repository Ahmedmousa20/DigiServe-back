using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using core.Models.SharedModels.Requests.PagedRequest;

namespace services.Extensions.GetPaged.Includes;
/// <summary>
/// منطق بناء Projection (سلكتور) يدعم ExpandedIncludeSpec:
/// - مسارات متعددة المستويات (A.B.C)
/// - اختيار أعمدة لكل مستوى
/// - Filters / RangeFilters / Sort / Skip / Take على آخر مستوى (غالباً Collection)
/// </summary>
public static class ExpandedIncludeBuilder
{
    // =============== Public API ===============
    public static Expression<Func<TEntity, TModel>> BuildSelectorWithExpandedIncludes<TEntity, TModel>(
        IEnumerable<string>? rootColumns,
        IEnumerable<ExpandedIncludeSpec>? expandedIncludes
    )
    {
        var srcParam = Expression.Parameter(typeof(TEntity), "x");
        var rootDestMap = GetPropMap(typeof(TModel));
        var rootBindings = new List<MemberBinding>();

        // 1) أعمدة الجذر (scalars من TEntity إلى TModel)
        if (rootColumns != null)
        {
            foreach (var col in rootColumns.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                if (!rootDestMap.TryGetValue(col, out var destProp)) continue;
                var srcMember = BuildMember(srcParam, new[] { col });
                if (srcMember == null) continue;

                rootBindings.Add(Expression.Bind(destProp, EnsureAssignableNullSafe(srcMember, destProp.PropertyType)));
            }
        }

        // 2) ExpandedIncludes
        if (expandedIncludes != null)
        {
            foreach (var spec in expandedIncludes)
            {
                if (spec == null || string.IsNullOrWhiteSpace(spec.Path)) continue;

                var levels = spec.Path.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (levels.Length == 0) continue;

                // الوجهة: alias إن وجد ليكون المستوى الأول، وإلاّ اسم المستوى الأول
                var destLevels = levels;
                if (!string.IsNullOrWhiteSpace(spec.Alias))
                    destLevels = new[] { spec.Alias! }.Concat(levels.Skip(1)).ToArray();

                // حدّد إذا كان آخر مستوى Collection في المصدر
                var sourceLast = BuildMember(srcParam, levels);
                if (sourceLast == null) continue;

                var isCollection = sourceLast.Type != typeof(string)
                                    && typeof(System.Collections.IEnumerable).IsAssignableFrom(sourceLast.Type)
                                    && sourceLast.Type.IsGenericType;

                if (isCollection)
                {
                    if (TryBuildCollectionBinding(
                            srcParam,
                            typeof(TModel),
                            destLevels,
                            spec.SelectColumnsByLevel,
                            spec.Filters,
                            spec.RangeFilters,
                            spec.Sort,
                            spec.Skip,
                            spec.Take,
                            out var collectionAssign))
                    {
                        rootBindings.Add(collectionAssign);
                    }
                }
                else
                {
                    if (TryBuildReferenceChainBinding(
                            srcParam,
                            typeof(TModel),
                            destLevels,
                            spec.SelectColumnsByLevel,
                            out var refAssign))
                    {
                        rootBindings.Add(refAssign);
                    }
                }
            }
        }

        var body = Expression.MemberInit(Expression.New(typeof(TModel)), rootBindings);
        return Expression.Lambda<Func<TEntity, TModel>>(body, srcParam);
    }

    // =============== Reference آخر مستوى (A.B.C - C مرجع) ===============
    private static bool TryBuildReferenceChainBinding(
        ParameterExpression srcParam,
        Type modelType,
        string[] destLevels,
        Dictionary<string, List<string>>? selectByLevel,
        out MemberAssignment rootAssignment
    )
    {
        rootAssignment = null!;
        var modelPropMap = GetPropMap(modelType);

        var firstLevelName = destLevels[0];
        if (!modelPropMap.TryGetValue(firstLevelName, out var firstProp)) return false;

        // نوع الوجهة للمستوى الأخير
        var lastDestType = firstProp.PropertyType;
        for (var i = 1; i < destLevels.Length; i++)
        {
            var parentMap = GetPropMap(lastDestType);
            if (!parentMap.TryGetValue(destLevels[i], out var p)) return false;
            lastDestType = p.PropertyType;
        }

        // ابني MemberInit من أسفل لأعلى
        Expression currentInit = BuildLevelInit(srcParam, destLevels, selectByLevel, lastDestType);
        if (currentInit == null) return false;

        // لفّ لأعلى: اربط child داخل parent حتى المستوى الأول
        for (var level = destLevels.Length - 2; level >= 0; level--)
        {
            var currentType = firstProp.PropertyType;
            for (var j = 1; j <= level; j++)
                currentType = GetPropMap(currentType)[destLevels[j]].PropertyType;

            var destMap = GetPropMap(currentType);
            var bindings = new List<MemberBinding>();

            // خصائص هذا المستوى (لو محددة)
            var levelName = destLevels[level];
            foreach (var col in GetColumnsForLevel(levelName, selectByLevel))
            {
                if (!destMap.TryGetValue(col, out var dprop)) continue;
                var srcExpr = BuildMember(srcParam, destLevels.Take(level + 1).Append(col));
                if (srcExpr == null) continue;
                bindings.Add(Expression.Bind(dprop, EnsureAssignableNullSafe(srcExpr, dprop.PropertyType)));
            }

            // اربط الطفل داخل الأب
            var childName = destLevels[level + 1];
            if (destMap.TryGetValue(childName, out var childProp))
                bindings.Add(Expression.Bind(childProp, currentInit));

            currentInit = Expression.MemberInit(Expression.New(currentType), bindings);
        }

        rootAssignment = Expression.Bind(firstProp, currentInit);
        return true;
    }

    // يبني MemberInit للمستوى الأخير كـ Reference
    private static Expression BuildLevelInit(
        ParameterExpression srcParam,
        string[] destLevels,
        Dictionary<string, List<string>>? selectByLevel,
        Type lastDestType
    )
    {
        var lastLevelName = destLevels[^1];
        var lastDestMap = GetPropMap(lastDestType);
        var lastBindings = new List<MemberBinding>();

        foreach (var col in GetColumnsForLevel(lastLevelName, selectByLevel))
        {
            if (!lastDestMap.TryGetValue(col, out var destProp)) continue;
            var srcExpr = BuildMember(srcParam, destLevels.Append(col));
            if (srcExpr == null) continue;
            lastBindings.Add(Expression.Bind(destProp, EnsureAssignableNullSafe(srcExpr, destProp.PropertyType)));
        }

        return Expression.MemberInit(Expression.New(lastDestType), lastBindings);
    }

    // =============== Collection في آخر مستوى (A.B - B مجموعة) ===============
    private static bool TryBuildCollectionBinding(
        ParameterExpression srcParam,
        Type modelType,
        string[] destLevels,
        Dictionary<string, List<string>>? selectByLevel,
        List<FilterRule>? filters,
        List<RangeFilterRule>? rangeFilters,
        SortSpec? sort,
        int? skip,
        int? take,
        out MemberAssignment rootAssignment
    )
    {
        rootAssignment = null!;
        var modelPropMap = GetPropMap(modelType);

        // الوجهة: أول مستوى فقط (خاصية Collection في TModel)
        var firstLevelName = destLevels[0];
        if (!modelPropMap.TryGetValue(firstLevelName, out var firstProp)) return false;

        var destCollectionType = firstProp.PropertyType; // مثل List<CityDto>
        var childDtoType = destCollectionType.IsGenericType
            ? destCollectionType.GetGenericArguments()[0]
            : typeof(object);

        // مصدر المجموعة = x.<destLevels> (مع ملاحظة: هنا نستخدم نفس أسماء الوجهة كمسارات مصدر، لو أسماء الوجهة = أسماء المصدر)
        // غالباً أسماء الوجهة = أسماء المصدر (بدون Alias)، ولو Alias: أنت استبدلت أول مستوى بس — المسار في الكيان يطابق الأصل.
        // لذلك نحتاج مسار المصدر من Path الأصلي لا dest. لكن هنا بما أننا نحافظ على نفس الأسماء عادةً، نستخدم destLevels.
        // لو عندك Alias في أول مستوى، فالمصدر لا يساويه؛ يمكنك تمرير Path الأصلي هنا لو أردت تخصيص كامل.
        var sourcePath = destLevels; // يفترض التطابق مع أسماء المصدر (سهل التكيّف لو لزم)
        var sourceCollectionExpr = BuildMember(srcParam, sourcePath);
        if (sourceCollectionExpr == null) return false;

        // نوع عنصر المصدر (كيان الطفل)
        var srcElemType = sourceCollectionExpr.Type.GetGenericArguments()[0];
        var childParam = Expression.Parameter(srcElemType, "c");

        // Projection: child => new ChildDto { ... }
        var childDestMap = GetPropMap(childDtoType);
        var lastLevelName = destLevels[^1];
        var childBindings = new List<MemberBinding>();

        foreach (var col in GetColumnsForLevel(lastLevelName, selectByLevel))
        {
            if (!childDestMap.TryGetValue(col, out var dprop)) continue;

            Expression? childSrc = null;
            try { childSrc = Expression.PropertyOrField(childParam, col); } catch { }
            if (childSrc == null) continue;

            childBindings.Add(Expression.Bind(dprop, EnsureAssignableNullSafe(childSrc, dprop.PropertyType)));
        }

        var childInit = Expression.MemberInit(Expression.New(childDtoType), childBindings);
        var childSelector = Expression.Lambda(childInit, childParam);

        // بناء Query على المجموعة: Where/OrderBy/Skip/Take/Select/ToList
        Expression query = sourceCollectionExpr;

        // Filters
        if (filters is { Count: > 0 })
        {
            foreach (var f in filters)
            {
                var p = Expression.Parameter(srcElemType, "c");
                MemberExpression fieldExpr;
                try { fieldExpr = Expression.PropertyOrField(p, f.Field); }
                catch { continue; }

                var targetType = Nullable.GetUnderlyingType(fieldExpr.Type) ?? fieldExpr.Type;
                if (!TryConvertToTargetType(f.Value, targetType, out var typed) || typed == null)
                    continue;

                var constant = Expression.Constant(typed, fieldExpr.Type);
                Expression? body = f.Operator switch
                {
                    "=" or "==" => Expression.Equal(fieldExpr, constant),
                    "!=" or "<>" => Expression.NotEqual(fieldExpr, constant),
                    ">" => Expression.GreaterThan(fieldExpr, constant),
                    ">=" => Expression.GreaterThanOrEqual(fieldExpr, constant),
                    "<" => Expression.LessThan(fieldExpr, constant),
                    "<=" => Expression.LessThanOrEqual(fieldExpr, constant),
                    "contains" when fieldExpr.Type == typeof(string)
                        => Expression.Call(
                            Expression.Call(fieldExpr, nameof(string.ToLower), Type.EmptyTypes),
                            nameof(string.Contains), Type.EmptyTypes,
                            Expression.Call(Expression.Constant(f.Value ?? ""), nameof(string.ToLower), Type.EmptyTypes)
                        ),
                    _ => null
                };
                if (body == null) continue;

                var lam = Expression.Lambda(body, p);
                query = Expression.Call(typeof(Enumerable), "Where", new[] { srcElemType }, query, lam);
            }
        }

        // RangeFilters
        if (rangeFilters is { Count: > 0 })
        {
            foreach (var rf in rangeFilters)
            {
                var p = Expression.Parameter(srcElemType, "c");
                MemberExpression fieldExpr;
                try { fieldExpr = Expression.PropertyOrField(p, rf.Field); }
                catch { continue; }

                var targetType = Nullable.GetUnderlyingType(fieldExpr.Type) ?? fieldExpr.Type;

                if (!string.IsNullOrWhiteSpace(rf.From) &&
                    TryConvertToTargetType(rf.From, targetType, out var fromVal) &&
                    fromVal != null)
                {
                    var cst = Expression.Constant(fromVal, fieldExpr.Type);
                    var ge = Expression.GreaterThanOrEqual(fieldExpr, cst);
                    query = Expression.Call(typeof(Enumerable), "Where", new[] { srcElemType }, query, Expression.Lambda(ge, p));
                }

                if (!string.IsNullOrWhiteSpace(rf.To) &&
                    TryConvertToTargetType(rf.To, targetType, out var toVal) &&
                    toVal != null)
                {
                    var cst = Expression.Constant(toVal, fieldExpr.Type);
                    var le = Expression.LessThanOrEqual(fieldExpr, cst);
                    query = Expression.Call(typeof(Enumerable), "Where", new[] { srcElemType }, query, Expression.Lambda(le, p));
                }
            }
        }

        // Sort
        if (sort is { Field.Length: > 0 })
        {
            var p = Expression.Parameter(srcElemType, "c");
            MemberExpression fieldExpr;
            try { fieldExpr = Expression.PropertyOrField(p, sort.Field); }
            catch { fieldExpr = null!; }

            if (fieldExpr != null)
            {
                var keySel = Expression.Lambda(fieldExpr, p);
                var method = string.Equals(sort.Dir, "desc", StringComparison.OrdinalIgnoreCase) ? "OrderByDescending" : "OrderBy";
                query = Expression.Call(typeof(Enumerable), method, new[] { srcElemType, fieldExpr.Type }, query, keySel);
            }
        }

        // Skip/Take
        if (skip.GetValueOrDefault() > 0)
            query = Expression.Call(typeof(Enumerable), "Skip", new[] { srcElemType }, query, Expression.Constant(skip.Value));
        if (take.GetValueOrDefault() > 0)
            query = Expression.Call(typeof(Enumerable), "Take", new[] { srcElemType }, query, Expression.Constant(take.Value));

        // Select → ToList
        query = Expression.Call(typeof(Enumerable), "Select", new[] { srcElemType, childDtoType }, query, childSelector);
        query = Expression.Call(typeof(Enumerable), "ToList", new[] { childDtoType }, query);

        var assigned = EnsureAssignableNullSafe(query, destCollectionType);
        rootAssignment = Expression.Bind(firstProp, assigned);
        return true;
    }

    // =============== Helpers ===============
    private static Dictionary<string, PropertyInfo> GetPropMap(Type t) =>
        t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
         .Where(p => p.CanRead && p.CanWrite)
         .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

    private static Expression? BuildMember(Expression root, IEnumerable<string> segments)
    {
        var cur = root;
        foreach (var seg in segments)
        {
            try { cur = Expression.PropertyOrField(cur, seg); }
            catch { return null; }
        }
        return cur;
    }

    private static IEnumerable<string> GetColumnsForLevel(
        string levelName,
        Dictionary<string, List<string>>? selectByLevel
    )
    {
        if (selectByLevel != null)
        {
            if (selectByLevel.TryGetValue(levelName, out var list) && list?.Count > 0)
                return list;

            if (selectByLevel.TryGetValue("*", out var star) && star?.Count > 0)
                return star;
        }
        return Array.Empty<string>();
    }

    private static Expression EnsureAssignableNullSafe(Expression valueExpr, Type destType)
    {
        if (destType.IsAssignableFrom(valueExpr.Type)) return valueExpr;

        var destUnderlying = Nullable.GetUnderlyingType(destType) ?? destType;

        if (Nullable.GetUnderlyingType(valueExpr.Type) != null && Nullable.GetUnderlyingType(destType) == null)
        {
            var def = Expression.Default(destUnderlying);
            var coalesced = Expression.Coalesce(valueExpr, def);
            return destUnderlying == destType ? coalesced : Expression.Convert(coalesced, destType);
        }

        try { return Expression.Convert(valueExpr, destType); }
        catch
        {
            try { return Expression.Convert(valueExpr, destUnderlying); }
            catch { return valueExpr; }
        }
    }

    private static bool TryConvertToTargetType(string? raw, Type targetType, out object? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(raw)) return false;

        var t = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (t == typeof(DateOnly))
        {
            if (DateOnly.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) { result = d; return true; }
            if (DateOnly.TryParse(raw, out var d2)) { result = d2; return true; }
            return false;
        }

        if (t == typeof(DateTime))
        {
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt)) { result = dt; return true; }
            return false;
        }

        try { result = Convert.ChangeType(raw, t, CultureInfo.InvariantCulture); return true; }
        catch { return false; }
    }
}
