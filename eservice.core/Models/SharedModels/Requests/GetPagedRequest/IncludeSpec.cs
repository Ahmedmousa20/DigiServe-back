namespace core.Models.SharedModels.Requests.PagedRequest;
/// <summary>
/// 🇸🇦 مواصفات Include بسيطة:
/// - <see cref="Table"/> اسم الـ Navigation المراد تضمينه (مستوى واحد فقط بالتصميم الحالي).
/// - <see cref="SelectColumns"/> قائمة أعمدة (Scalar) مطلوبة من الكيان المدرج.
///   *ملاحظة:* اختيار الأعمدة يطبق فقط عند استخدامك طبقة تشكيل/إسقاط (Projection/Shape) تدعم ذلك.
///   أما EF Core فـ string Include وحده لا يقيّد الأعمدة فعليًا.
///
/// 🇬🇧 Simple Include specification:
/// - <see cref="Table"/> is the navigation property name to include (single level).
/// - <see cref="SelectColumns"/> are scalar fields you want from the included entity.
///   *Note:* Column selection requires your projection/shaping layer; EF's string Include
///   by itself does not limit selected columns.
///
/// أمثلة JSON (API Examples)
///
/// 1) تضمين مرجع واحد (Department) مع أعمدة محددة
/// {
///   "Table": "Department",
///   "SelectColumns": ["Id", "Name"]
/// }
///
/// 2) أكثر من Include داخل PagedRequest
/// {
///   "Page": 1,
///   "PageSize": 20,
///   "Includes": [
///     { "Table": "Department", "SelectColumns": ["Id", "Name"] },
///     { "Table": "JobTitle",   "SelectColumns": ["Id", "Title"] }
///   ]
/// }
///
/// 3) بدون SelectColumns (يُترك اختيار الأعمدة للـ Projection الافتراضي لديك)
/// {
///   "Table": "Manager"
/// }
///
/// ملاحظات | Notes:
/// - يُفضّل استخدام قائمة بيضاء (allowedIncludes) من السيرفر للتحكم بما يُسمح تضمينه.
/// - إذا كنت تستخدم Projection (مثل Select أو ProjectTo) للحصول على DTO، غالبًا **لا تحتاج Include**
///   لأن الـ Projection يتحول إلى JOIN/SELECT مباشر. استخدم Include فقط عند الحاجة لتحميل الكيان والملاحة في الذاكرة.
/// - هذا الموديل يدعم مستوى واحد فقط بالاسم (مثال: "Department"). لو أردت مسارًا متعدد المستويات
///   استخدم مواصفة أخرى مثل ExpandedIncludeSpec أو فعّل دعم dot-path بتوسعة التنفيذ.
/// </summary>
public class IncludeSpec
{
    public string? Table { get; set; } // "Department", "JobTitle"
    public List<string>? SelectColumns { get; set; } = new();
}
