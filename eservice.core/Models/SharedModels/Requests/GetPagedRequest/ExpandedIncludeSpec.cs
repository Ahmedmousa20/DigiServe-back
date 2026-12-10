namespace core.Models.SharedModels.Requests.PagedRequest;
public sealed class ExpandedIncludeSpec
{
    // مسار الـ navigation: ممكن يكون مستوى واحد أو أكتر
    // أمثلة: "Department", "Department.Manager", "Phones", "Orders.Items.Product"
    public string Path { get; set; } = default!;

    // لو عايز تظهر النتيجة تحت اسم مختلف (بدل اسم الـ nav)
    public string? Alias { get; set; }

    // اختيار أعمدة في كل مستوى من المسار (اختياري)
    // المفتاح = اسم المستوى، أو "*" لمستوى أخير/افتراضي
    // مثال: { "Department": ["Id","Name"], "Manager": ["Id","FullName"] }
    public Dictionary<string, List<string>>? SelectColumnsByLevel { get; set; }

    // فلاتر تُطبّق على آخر مستوى في المسار (عادةً child/collection)
    public List<FilterRule>? Filters { get; set; } = new();

    public List<RangeFilterRule>? RangeFilters { get; set; } = new();

    // ترتيب و pagination على الـ child (لو collection)
    public SortSpec? Sort { get; set; }
    public int? Skip { get; set; }
    public int? Take { get; set; }
}

/// <summary>
/// 🇸🇦 يعرّف مسار ملاحة (Navigation Path) يمكن أن يكون من مستوى واحد أو أكثر،
///— ويحدد الأعمدة المختارة لكل مستوى، مع إمكانية تطبيق فلاتر/مدى/ترتيب/تقسيم صفحات على المستوى الأخير(غالبًا Collection).
///
/// 🇬🇧 Describes a navigation path (single or multi-level) and the selected fields per level,
/// with optional filters/range/sort/paging that apply to the last level (often a collection).
///
/// أمثلة JSON (لواجهة الـ API) | JSON Examples (for API)
///
/// 1) مستوى واحد / Single level
/// {
///   "Path": "Department",
///   "Alias": "dept",
///   "SelectColumnsByLevel": {
///     "Department": ["Id", "Name"]
///   }
/// }
///
/// 2) مستويان مع أعمدة لكل مستوى / Two levels with per-level columns
/// {
///   "Path": "Department.Manager",
///   "SelectColumnsByLevel": {
///     "Department": ["Id", "Name"],
///     "Manager": ["Id", "FullName", "Email"]
///   }
/// }
///
/// 3) مجموعة بمستوى أخير + فلاتر/مدى/ترتيب/تقسيم صفحات
///    Collection as last level + filters/range/sort/paging
/// {
///   "Path": "Orders.Items",
///   "Alias": "orderItems",
///   "SelectColumnsByLevel": {
///     "Orders": ["Id", "OrderNo", "CreatedAt"],
///     "Items":  ["Id", "ProductId", "Qty", "UnitPrice"]
///   },
///   "Filters": [ { "Field": "ProductId", "Operator": "in", "Value": "1001,1002" } ],
///   "RangeFilters": [ { "Field": "UnitPrice", "From": "10", "To": "200" } ],
///   "Sort": { "Field": "Qty", "Dir": "desc" },
///   "Skip": 0,
///   "Take": 20
/// }
///
/// 4) استخدام "*" للمستوى الأخير / Using "*" for the last level
/// {
///   "Path": "Phones",
///   "SelectColumnsByLevel": {
///     "*": ["Number", "Type"]
///   },
///   "Sort": { "Field": "Type", "Dir": "asc" },
///   "Take": 5
/// }
///
/// ملاحظات | Notes:
/// - يتم تطبيق Filters/RangeFilters/Sort/Skip/Take على "آخر مستوى" في Path فقط.
/// - مفاتيح SelectColumnsByLevel يجب أن تطابق أسماء المستويات في Path (أو استخدم "*" للمستوى الأخير).
/// - يُفضّل استخدام قوائم بيضاء (whitelists) لأسماء المستويات والحقول.
/// </summary>
