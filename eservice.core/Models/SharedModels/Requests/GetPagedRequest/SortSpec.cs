

namespace core.Models.SharedModels.Requests.PagedRequest;
/// <summary>
/// 🇸🇦 مواصفات الفرز (Sorting):
/// - <see cref="Field"/> اسم الحقل المراد الفرز عليه.
/// - <see cref="Dir"/> اتجاه الفرز: "asc" أو "desc".
///
/// 🇬🇧 Sorting specification:
/// - <see cref="Field"/> is the property name to sort by.
/// - <see cref="Dir"/> is sort direction: "asc" or "desc".
///
/// السلوك | Behavior:
/// - يتم تطبيق فرز بحقل واحد (Single-field).
/// - إن لم تُحدَّد Dir تُفهم عادةً كـ "asc" (حسب تنفيذك).
/// - يوصى بفرض قائمة بيضاء (allowedSortFields) لحماية الحقول المسموح فرزها.
///
/// أمثلة JSON (API):
///
/// 1) فرز تصاعدي حسب اسم
/// {
///   "Field": "Name",
///   "Dir": "asc"
/// }
///
/// 2) فرز تنازلي حسب تاريخ الإنشاء
/// {
///   "Field": "CreatedAt",
///   "Dir": "desc"
/// }
///
/// 3) داخل PagedRequest كامل
/// {
///   "Page": 1,
///   "PageSize": 20,
///   "Sort": { "Field": "CreatedAt", "Dir": "desc" }
/// }
///
/// ملاحظات | Notes:
/// - يجب أن يطابق Field اسم خاصية حقيقية قابلة للوصول في الـ entity/DTO.
/// - عند استخدام Projection (Select)، تأكد من أن حقل الفرز موجود في الإسقاط الناتج.
/// - لتقديم تجربة ثابتة، وفّر فرزًا افتراضيًا (مثلاً CreatedAt desc) عند غياب Sort من الطلب.
/// </summary>
public class SortSpec
{
    public string? Field { get; set; }
    public string? Dir { get; set; } // "asc" | "desc"
}
