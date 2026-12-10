

namespace core.Models.SharedModels.Requests.PagedRequest;
/// <summary>
/// 🇸🇦 مواصفات البحث العام (Global Search):
/// - قيمة نصّية واحدة تُبحث بـ LIKE عبر مجموعة أعمدة محددة.
/// - مفيدة للـ "بحث سريع" على أكثر من حقل في نفس الوقت.
///
/// 🇬🇧 Global search specification:
/// - A single text value searched via LIKE across selected columns.
/// - Useful for "quick search" over multiple fields.
///
/// السلوك الافتراضي | Behavior:
/// - ينفّذ OR عبر الأعمدة المحددة: (FullName LIKE %value% OR Email LIKE %value% ...)
/// - يستخدم EF.Functions.Like مع هروب الرموز الخاصة ([, %, _).
/// - حساسية الأحرف تعتمد على Collation/DB؛ التنفيذ الحالي يمرر النص كما هو (يمكن ضبط Collation إن لزم).
///
/// أمثلة JSON (API):
///
/// 1) بحث في عمودين
/// {
///   "Value": "mohamed",
///   "Columns": ["FullName", "Email"]
/// }
///
/// 2) بحث في عدة أعمدة (اسم/موبايل/عنوان)
/// {
///   "Value": "nasr city",
///   "Columns": ["FullName", "Mobile", "Address"]
/// }
///
/// 3) مدخل واجهة PagedRequest (مثال متكامل)
/// {
///   "Page": 1,
///   "PageSize": 20,
///   "GlobalSearch": {
///     "Value": "atec",
///     "Columns": ["Name", "Email", "CityName"]
///   }
/// }
///
/// ملاحظات | Notes:
/// - احرص على استخدام قائمة بيضاء (allowedColumns) من السيرفر للأمان.
/// - يفضّل قصّ القيمة إلى طول منطقي (مثلاً 200 حرف) لمنع الاستهلاك الزائد.
/// - الأعمدة يجب أن تكون نصية (string). الأعمدة غير النصية تُتجاهل تلقائيًا.
/// - لو لم تُرسل أعمدة، لن يتم تطبيق البحث (أو اجعل للسيرفر أعمدة افتراضية).
/// </summary>
public class GlobalSearchSpec
{
    public string? Value { get; set; } = default!;

    // الأعمدة التي يُجرى عليها LIKE
    // مثال: ["FullName", "Email", "Mobile", "Address"]
    public List<string>? Columns { get; set; } = new();
}
