

namespace core.Models.SharedModels.Requests.PagedRequest;
/// <summary>
/// 🇸🇦 مواصفات الإسقاط (Select/Projection) على مستوى الـ API:
/// - تحدد قائمة أعمدة نصّية تُحوَّل لاحقًا إلى تعبير إسقاط (مثلاً: x => new TModel { ... }).
/// - الصيغ المدعومة لكل بند:
///     • "Prop"
///     • "Nav.Prop"
///     • "Nav.Prop as Alias"
///     • "Nav.Prop:Alias"
///
/// 🇬🇧 Projection (Select) specification at the API level:
/// - Provides string column specs that are transformed into a projection expression.
/// - Supported item formats:
///     • "Prop"
///     • "Nav.Prop"
///     • "Nav.Prop as Alias"
///     • "Nav.Prop:Alias"
///
/// السلوك | Behavior:
/// - الأعمدة غير الصحيحة أو غير المسموح بها تُتجاهَل بأمان.
/// - من الأفضل فرض قوائم بيضاء: allowedSourcePaths (مسارات المصدر) و allowedDestProps (خصائص الموديل الوجهة).
/// - في التنفيذ القياسي: المسارات يجب أن تنتهي بقيمة Scalar/Property (لا Collections في منتصف المسار).
/// - عند عدم تزويد Columns قد يتم استخدام إسقاط افتراضي (حسب طبقة التنفيذ لديك).
///
/// أمثلة JSON (API):
///
/// 1) أعمدة من الجذر فقط / Root-only
/// {
///   "Columns": ["Id", "Name", "CreatedAt"]
/// }
///
/// 2) أعمدة من ملاحة مستوى واحد / Single-level navigation
/// {
///   "Columns": ["Department.Id", "Department.Name"]
/// }
///
/// 3) استخدام Alias بصيغة as أو :
/// {
///   "Columns": [
///     "FullName as name",
///     "Department.Name:departmentName"
///   ]
/// }
///
/// 4) إسقاط مختلط لجذر + ملاحة (لـ DTO بسيط)
/// {
///   "Columns": [
///     "Id",
///     "FullName as name",
///     "Email",
///     "Department.Id:departmentId",
///     "Department.Name:departmentName"
///   ]
/// }
///
/// 5) داخل PagedRequest كامل
/// {
///   "Page": 1,
///   "PageSize": 20,
///   "GlobalSearch": { "Value": "atec", "Columns": ["Name", "Email"] },
///   "Filters": [ { "Field": "IsActive", "Operator": "=", "Value": "true" } ],
///   "Sort": { "Field": "CreatedAt", "Dir": "desc" },
///   "Select": {
///     "Columns": [
///       "Id",
///       "FullName as name",
///       "Department.Name:departmentName"
///     ]
///   }
/// }
///
/// ملاحظات | Notes:
/// - حساسية حالة الأحرف تعتمد على تنفيذك؛ غالبًا يتم التعامل معها بشكل غير حساس (IgnoreCase).
/// - إذا كان الـ TModel الوجهة لا يحتوي خاصية بالاسم (Alias) فسيتم تجاهل هذا البند.
/// - وفّر توثيق/تحقق واضح لأسماء المسارات والأعمدة لتجنّب أخطاء وقت الترجمة/التنفيذ.
/// </summary>
public class SelectSpec
{
    public List<string>? Columns { get; set; } = new();
}
