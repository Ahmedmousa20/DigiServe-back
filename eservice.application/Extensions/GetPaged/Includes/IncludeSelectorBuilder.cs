using System.Linq.Expressions;
using System.Reflection;
using core.Models.SharedModels.Requests.PagedRequest;

namespace services.Extensions.GetPaged.Includes;
public static class IncludeSelectorBuilder
{
    public static Expression<Func<TEntity, TModel>> BuildSelectorFromIncludes<TEntity, TModel>(
        IEnumerable<string>? rootColumns,
        List<IncludeSpec>? includes,
        IEnumerable<string>? allowedSelectFields = null
    )
    {
        var srcParam = Expression.Parameter(typeof(TEntity), "x");
        var rootBindings = new List<MemberBinding>();
        var modelPropMap = GetPropMap(typeof(TModel));
        // Optional: enforce allowed fields
        HashSet<string>? allowedSet = allowedSelectFields is not null
        ? new HashSet<string>(allowedSelectFields, StringComparer.OrdinalIgnoreCase)
        : null;
        // 1) أعمدة الجذر
        if (rootColumns != null)
        {
            foreach (var col in rootColumns.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                if (allowedSet != null && !allowedSet.Contains(col)) continue;


                if (!modelPropMap.TryGetValue(col, out var destProp)) continue;
                var srcExpr = BuildMember(srcParam, new[] { col });
                if (srcExpr == null) continue;


                rootBindings.Add(Expression.Bind(destProp, EnsureAssignableNullSafe(srcExpr, destProp.PropertyType)));
            }
        }

        // 2) includes (Reference أو Collection)
        if (includes != null)
        {
            foreach (var inc in includes)
            {
                if (inc == null || string.IsNullOrWhiteSpace(inc.Table)) continue;

                var navName = inc.Table.Trim();

                // مصدر الـ nav على الـ entity
                var srcNavExpr = BuildMember(srcParam, new[] { navName });
                if (srcNavExpr == null) continue;

                // وجهة الـ nav على الـ TModel (لازم خاصية بنفس الاسم)
                if (!modelPropMap.TryGetValue(navName, out var destNavProp)) continue;

                var isCollectionSource = IsEnumerableButNotString(srcNavExpr.Type) && srcNavExpr.Type.IsGenericType;
                var isCollectionDest = IsEnumerableButNotString(destNavProp.PropertyType) && destNavProp.PropertyType.IsGenericType;

                if (!isCollectionSource)
                {
                    // ===== Reference (virtual) =====
                    var assign = BuildReferenceBinding(
                        srcParam,
                        srcNavExpr,
                        destNavProp,
                        inc.SelectColumns ?? new List<string>()
                    );

                    if (assign != null) rootBindings.Add(assign);
                }
                else
                {
                    // ===== Collection (list) =====
                    // لازم الـ TModel يمتلك List<ChildDto> أو IEnumerable<ChildDto> في نفس الخاصية (Regions مثلاً)
                    if (!isCollectionDest) continue;

                    var assign = BuildCollectionBinding(
                        srcNavExpr,
                        destNavProp,
                        inc.SelectColumns ?? new List<string>()
                    );

                    if (assign != null) rootBindings.Add(assign);
                }
            }
        }

        var body = Expression.MemberInit(Expression.New(typeof(TModel)), rootBindings);
        return Expression.Lambda<Func<TEntity, TModel>>(body, srcParam);
    }

    // ===== Reference binding: Dept (entity) -> DeptDto (model) مع أعمدة مختارة =====
    private static MemberAssignment? BuildReferenceBinding(
        ParameterExpression srcParam,
        Expression srcNavExpr,                  // x.Department
        PropertyInfo destNavProp,               // TModel.Department (نوع DTO)
        IEnumerable<string> selectColumns
    )
    {
        var destType = destNavProp.PropertyType;                         // DepartmentDto
        var destMap = GetPropMap(destType);

        var bindings = new List<MemberBinding>();
        foreach (var col in selectColumns.Where(c => !string.IsNullOrWhiteSpace(c)))
        {
            if (!destMap.TryGetValue(col, out var destProp)) continue;

            // x.Department.<col>
            var childExpr = SafePropertyOrField(srcNavExpr, col);
            if (childExpr == null) continue;

            bindings.Add(Expression.Bind(destProp, EnsureAssignableNullSafe(childExpr, destProp.PropertyType)));
        }

        var init = Expression.MemberInit(Expression.New(destType), bindings);
        return Expression.Bind(destNavProp, init);
    }

    // ===== Collection binding: Regions (ICollection<Region>) -> List<RegionDto> مع أعمدة مختارة =====
    private static MemberAssignment? BuildCollectionBinding(
        Expression srcCollectionExpr,          // x.Regions
        PropertyInfo destCollectionProp,       // TModel.Regions : List<RegionDto>
        IEnumerable<string> selectColumns
    )
    {
        var srcElemType = srcCollectionExpr.Type
         .GetInterfaces()
         .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>))
         .GetGenericArguments()[0];
        // Region (entity)
        var destElemType = destCollectionProp.PropertyType.GetGenericArguments()[0];            // RegionDto (model)
        var destElemMap = GetPropMap(destElemType);

        // 1) قسّم الأعمدة: Region-level vs Nested (Cities.*)
        var regionCols = new List<string>();
        var nestedCols = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        foreach (var raw in selectColumns.Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            var s = raw.Trim();
            var dot = s.IndexOf('.');
            if (dot < 0)
                regionCols.Add(s);
            else
            {
                var nav = s[..dot].Trim();         // e.g. "Cities"
                var col = s[(dot + 1)..].Trim();   // e.g. "Name"
                if (!nestedCols.TryGetValue(nav, out var list))
                {
                    list = new List<string>();
                    nestedCols[nav] = list;
                }
                list.Add(col);
            }
        }

        // 2) c => new RegionDto { <region props> ... (Nested later) }
        var cParam = Expression.Parameter(srcElemType, "c");
        var regionBinds = new List<MemberBinding>();

        foreach (var col in regionCols)
        {
            if (!destElemMap.TryGetValue(col, out var dprop)) continue;
            var src = SafePropertyOrField(cParam, col);   // c.Name / c.NameAr / ...
            if (src == null) continue;

            regionBinds.Add(Expression.Bind(dprop, EnsureAssignableNullSafe(src, dprop.PropertyType)));
        }

        // 3) لكل مجموعة Nested (Cities -> [Name, NameAr, ...])
        foreach (var kv in nestedCols)
        {
            var childNavName = kv.Key;               // "Cities"
            var childCols = kv.Value;             // ["Name","NameAr",...]

            // على الـ RegionDto لازم Property بنفس الاسم (Cities) ونوعها List<CityDto>
            if (!destElemMap.TryGetValue(childNavName, out var childDestProp)) continue;
            if (!childDestProp.PropertyType.IsGenericType) continue;

            var childDtoType = childDestProp.PropertyType.GetGenericArguments()[0]; // CityDto
            var childDtoMap = GetPropMap(childDtoType);

            // مصدر المجموعة: c.Cities
            var srcChildCollection = SafePropertyOrField(cParam, childNavName);
            if (srcChildCollection == null) continue;

            var srcChildElemType = srcChildCollection.Type.GetGenericArguments()[0]; // City (entity)
            var xParam = Expression.Parameter(srcChildElemType, "x");

            // x => new CityDto { ... }
            var childBinds = new List<MemberBinding>();
            foreach (var cc in childCols)
            {
                if (!childDtoMap.TryGetValue(cc, out var cdprop)) continue;
                var xSrc = SafePropertyOrField(xParam, cc);     // x.Name / x.NameAr / ...
                if (xSrc == null) continue;

                childBinds.Add(Expression.Bind(cdprop, EnsureAssignableNullSafe(xSrc, cdprop.PropertyType)));
            }

            var childInit = Expression.MemberInit(Expression.New(childDtoType), childBinds);
            var childSel = Expression.Lambda(childInit, xParam);
            // c.Cities.Select(childSel).ToList()
            Expression childQuery = Expression.Call(
                typeof(Enumerable), "Select",
                new[] { srcChildElemType, childDtoType },
                srcChildCollection, childSel
            );

            childQuery = Expression.Call(
                typeof(Enumerable), "ToList",
                new[] { childDtoType },
                childQuery
            );

            // Bind داخل RegionDto: Cities = <childQuery>
            var assigned = EnsureAssignableNullSafe(childQuery, childDestProp.PropertyType);
            regionBinds.Add(Expression.Bind(childDestProp, assigned));
        }

        // 4) ابني Select للـ Regions: x.Regions.Select(c => new RegionDto { ... }).ToList()
        var regionInit = Expression.MemberInit(Expression.New(destElemType), regionBinds);
        var selector = Expression.Lambda(regionInit, cParam);

        Expression query = Expression.Call(
            typeof(Enumerable), "Select",
            new[] { srcElemType, destElemType },
            srcCollectionExpr, selector
        );

        query = Expression.Call(
            typeof(Enumerable), "ToList",
            new[] { destElemType },
            query
        );

        var finalAssigned = EnsureAssignableNullSafe(query, destCollectionProp.PropertyType);
        return Expression.Bind(destCollectionProp, finalAssigned);
    }

    // ===== Helpers =====
    private static Dictionary<string, PropertyInfo> GetPropMap(Type t) =>
        t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
         .Where(p => p.CanRead && p.CanWrite)
         .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

    private static Expression? BuildMember(Expression root, IEnumerable<string> segs)
    {
        var cur = root;
        foreach (var s in segs)
        {
            cur = SafePropertyOrField(cur, s);
            if (cur == null) return null;
        }
        return cur;
    }

    private static Expression? SafePropertyOrField(Expression expr, string name)
    {
        try { return Expression.PropertyOrField(expr, name); }
        catch { return null; }
    }

    private static Expression EnsureAssignableNullSafe(Expression valueExpr, Type destType)
    {
        if (destType.IsAssignableFrom(valueExpr.Type)) return valueExpr;

        var destUnderlying = Nullable.GetUnderlyingType(destType) ?? destType;

        // Nullable source -> non-nullable dest => coalesce(default)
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

    private static bool IsEnumerableButNotString(Type t) =>
        t != typeof(string) && typeof(System.Collections.IEnumerable).IsAssignableFrom(t);
}
