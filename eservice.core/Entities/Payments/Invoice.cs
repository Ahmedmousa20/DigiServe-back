using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Lookup;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Payments;

// فهارس مقترحة: رقم الفاتورة فريد، واستعلامات شائعة على IsPaid وDueDate
[
    Table("Invoice", Schema = "Payment"),
    Index(nameof(FKRequestId), IsUnique = false),
    Index(nameof(InvoiceNumber), IsUnique = true)
]
public class Invoice : TransactionEntityBase, IEntityMarker
{
    // معرّف الطلب الخارجي (لو GUID كسلسلة استخدم طول 36)
    [Required]
    public string FKRequestId { get; set; }

    // نوع الخدمة
    [Range(0, int.MaxValue)]
    public int ServiceType { get; set; }

    // رقم الفاتورة — غالبًا فريد
    [Required]
    [StringLength(250)]
    public string InvoiceNumber { get; set; }

    // حالة السداد
    [Required]
    public bool IsPaid { get; set; } = false;

    // فشل تسجيل الفاتورة لدى سداد (تحصيل): لا تُحذف الفاتورة حتى لا يُعاد استخدام رقمها،
    // ويتم استبعادها من كل الاستعلامات عبر Global Query Filter.
    [Required]
    public bool IsTahseelFailed { get; set; } = false;

    // إجمالي المبلغ
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 999_999_999_999.99)]
    public decimal Amount { get; set; }

    // المتبقي للدفع
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 999_999_999_999.99)]
    public decimal? AmountDue { get; set; }

    // تاريخ الدفع (لو ممكن تكون الفاتورة غير مدفوعة، يفضل جعله nullable)
    [DataType(DataType.Date)]
    public DateTime? PaymentDate { get; set; }

    // تاريخ الاستحقاق
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    // تاريخ الانقضاء
    [DataType(DataType.Date)]
    public DateTime? ExpiryDate { get; set; }

    public int FkBankId { get; set; }

    // لو لازم بنك دائماً: [Required]
    [ForeignKey(nameof(FkBankId))]
    public LookUp Lookup { get; set; } = null!;

    // ملاحظات
    [StringLength(1000)]
    public string? Note { get; set; }

    // حساب الفاتورة (IBAN حتى 34 حرف؛ عدّل لو عندك صيغة مختلفة)
    [StringLength(34, MinimumLength = 8)]
    public string InvoiceAccount { get; set; } = null!;

    public bool CanBePaid(DateTime utcNow, int? latestInvoiceId) =>
        !IsPaid
        && latestInvoiceId.HasValue
        && Id == latestInvoiceId.Value
        && (!ExpiryDate.HasValue || ExpiryDate.Value > utcNow);
}
