

namespace core.Models.SharedModels.Requests.PagedRequest;
/// <summary>
/// 🇸🇦 قاعدة فلترة مفردة (Single-value/Unary) تُطبَّق على خاصية واحدة.
/// تدعم المشغّلات التالية:
///   - مساواة/عدم مساواة: "=", "==", "!=", "<>"
///   - مقارنة: ">", ">=", "<", "<="
///   - نصوص: "contains", "startsWith", "endsWith"
///   - مجموعات: "in", "notIn"  (قائمة قيم مفصولة بفواصل)
///   - null: "isNull", "isNotNull"  (لا تحتاج قيمة)
///
/// 🇬🇧 Single-field filter rule.
/// Supported operators:
///   - Equality/Inequality: "=", "==", "!=", "<>"
///   - Comparisons: ">", ">=", "<", "<="
///   - String ops: "contains", "startsWith", "endsWith"
///   - Set ops: "in", "notIn"  (comma-separated list)
///   - Null checks: "isNull", "isNotNull"  (no value required)
///
/// ملاحظات | Notes:
/// - Field: اسم خاصية مباشرة في الـ entity (بدون dot-path). إن أردت دعم dot-path يجب توسعة التنفيذ.
/// - Value: تُحوَّل تلقائيًا للنوع الهدف (int/decimal/DateTime/DateOnly/bool/enum...) حسب تعريف الخاصية.
/// - "in"/"notIn": استخدم "1,2,3" أو "A,B,C" (تفصل بفواصل مع تجاهل المسافات).
/// - "isNull"/"isNotNull": تجاهل Value (تُهمل إن وُجدت).
/// - يفضّل فرض قوائم بيضاء (whitelists) للأعمدة المسموح فلترتها.
/// - التحويلات تستخدم ثقافة Invariant؛ تواريخ مقترحة: "yyyy-MM-dd" لـ DateOnly.
///
/// أمثلة JSON (لواجهة الـ API) | JSON Examples (for API)
///
/// مساواة / Equality
/// { "Field": "Status", "Operator": "=",  "Value": "Active" }
/// { "Field": "Id",     "Operator": "==", "Value": "100" }
///
/// عدم مساواة / Inequality
/// { "Field": "Status", "Operator": "!=", "Value": "Archived" }
/// { "Field": "Code",   "Operator": "<>", "Value": "X123" }
///
/// أكبر / GreaterThan
/// { "Field": "Price",  "Operator": ">",  "Value": "100.50" }
///
/// أكبر أو يساوي / GreaterOrEqual
/// { "Field": "Age",    "Operator": ">=", "Value": "18" }
///
/// أصغر / LessThan
/// { "Field": "Stock",  "Operator": "<",  "Value": "50" }
///
/// أصغر أو يساوي / LessOrEqual
/// { "Field": "Rank",   "Operator": "<=", "Value": "3" }
///
/// نص يحتوي / String contains
/// { "Field": "FullName",   "Operator": "contains",   "Value": "mohamed" }
///
/// يبدأ بـ / String startsWith
/// { "Field": "Email",      "Operator": "startsWith", "Value": "info@" }
///
/// ينتهي بـ / String endsWith
/// { "Field": "FileName",   "Operator": "endsWith",   "Value": ".pdf" }
///
/// داخل مجموعة / In
/// { "Field": "CityId",     "Operator": "in",    "Value": "1, 2, 5" }
/// { "Field": "Category",   "Operator": "in",    "Value": "Electronics,Books,Toys" }
///
/// خارج مجموعة / NotIn
/// { "Field": "Role",       "Operator": "notIn", "Value": "Guest,Blocked" }
///
/// يساوي null / IsNull (لا حاجة لقيمة)
/// { "Field": "DeletedAt",  "Operator": "isNull" }
///
/// لا يساوي null / IsNotNull (لا حاجة لقيمة)
/// { "Field": "DeletedAt",  "Operator": "isNotNull" }
///
/// أمثلة متقدّمة | Advanced examples
///
/// تاريخ (DateOnly) بين قيمتين استخدم RangeFilterRule بدلاً من FilterRule.
/// أما لمقارنة واحدة:
/// { "Field": "BirthDate", "Operator": ">=", "Value": "1995-01-01" }
///
/// أرقام/عُملات:
/// { "Field": "UnitPrice", "Operator": "<=", "Value": "250.00" }
///
/// Boolean:
/// { "Field": "IsActive",  "Operator": "=",  "Value": "true" }
///
/// Enum بالاسم:
/// { "Field": "OrderStatus", "Operator": "=", "Value": "Shipped" }
///
/// مثال مصفوفة فلاتر (AND بين البنود):
/// [
///   { "Field": "IsActive", "Operator": "=",        "Value": "true" },
///   { "Field": "CityId",   "Operator": "in",       "Value": "10,12" },
///   { "Field": "Name",     "Operator": "contains", "Value": "atec"  }
/// ]
/// </summary>
public class FilterRule
{
    public string? Field { get; set; } = default!;
    public string? Operator { get; set; } = "="; // "=", ">=", "<=", "contains", "in", "notIn", "isNull", "isNotNull", ...
    public string? Value { get; set; }
}

