

namespace core.Models.SharedModels.Requests.PagedRequest;
/// <summary>
/// 🇸🇦 قاعدة "فلتر مدى" تُطبَّق على خاصية واحدة قابلة للمقارنة:
///      From ⇒ حد أدنى شامل (>=) ، To ⇒ حد أقصى شامل (<=)
/// تدعم الأنواع القابلة للمقارنة مثل: int, long, decimal, double, float, DateTime, DateOnly.
///
/// 🇬🇧 A "range filter" rule applied to a single comparable field:
///      From ⇒ inclusive lower bound (>=), To ⇒ inclusive upper bound (<=)
/// Supports comparable types like: int, long, decimal, double, float, DateTime, DateOnly.
///
/// السلوك | Behavior:
/// - إذا أُرسِل From فقط ⇒ x >= From
/// - إذا أُرسِل To فقط   ⇒ x <= To
/// - إذا أُرسِلا معًا     ⇒ From <= x <= To  (كلاهما شاملان)
///
/// التحويل | Conversion:
/// - يتم تحويل القيم نصيًّا إلى نوع الخاصية الهدف باستخدام Culture Invariant.
/// - يوصى لتواريخ DateOnly باستخدام الصيغة "yyyy-MM-dd".
/// - DateTime يُفسَّر محليًا حسب التنفيذ الحالي (AssumeLocal).
///
/// أمثلة JSON (API):
///
/// 1) أعداد صحيحة / Integers
/// { "Field": "Stock", "From": "10", "To": "100" }
/// { "Field": "Age",   "From": "18" }            // >= 18
/// { "Field": "Rank",                 "To": "3"} // <= 3
///
/// 2) أسعار/كسور عشرية / Decimals
/// { "Field": "UnitPrice", "From": "9.99", "To": "199.99" }
///
/// 3) تاريخ يومي / DateOnly (صيغة موصى بها)
/// { "Field": "BirthDate", "From": "1990-01-01", "To": "2005-12-31" }
///
/// 4) تاريخ ووقت / DateTime
/// { "Field": "CreatedAt", "From": "2025-01-01T00:00:00", "To": "2025-12-31T23:59:59" }
///
/// 5) حدود مفتوحة / Open-ended
/// { "Field": "LastLoginAt", "From": "2025-01-01T00:00:00" } // من هذا التاريخ فصاعدًا
/// { "Field": "Score",                        "To": "80" }   // حتى هذا الحد
///
/// ملاحظات | Notes:
/// - Field يجب أن يشير إلى خاصية مباشرة في الـ entity (بدون dot-path) ما لم توسّع التنفيذ لدعم ذلك.
/// - يُفضّل فرض قائمة بيضاء للأعمدة المسموح تطبيق Range عليها (allowedFields).
/// - إذا كانت القيمة غير قابلة للتحويل لنوع الحقل، يتم تجاهل الفلتر بأمان.
/// - المقارنات شاملة للحدود (Inclusive).
/// </summary>
public class RangeFilterRule
{
    public string? Field { get; set; } = default!;

    public string? From { get; set; }  // inclusive lower bound
    public string? To { get; set; }    // inclusive upper bound
}
