using System.ComponentModel.DataAnnotations;
using core.Entities.Payments;
using Core.Entities;

namespace core.Models.Payments;

public class InvoiceModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    // معرّف الطلب (لو GUID كسلسلة غالبًا 36؛ غيّر الطول حسب حالتك)
    [Required(ErrorMessage = "FKRequestId مطلوب.")]
    [StringLength(64, ErrorMessage = "FKRequestId الحد الأقصى {1} حرفاً.")]
    public string FKRequestId { get; set; } = null!;

    // نوع الخدمة (لو عندك enum فكر تتحقق أنه ضمن القيم المسموحة)
    [Range(0, int.MaxValue, ErrorMessage = "ServiceType يجب أن يكون قيمة موجبة.")]
    public int ServiceType { get; set; }

    // رقم الفاتورة
    [Required(ErrorMessage = "InvoiceNumber مطلوب.")]
    [StringLength(250)]
    public string InvoiceNumber { get; set; }

    // حالة السداد
    [Required]
    public bool IsPaid { get; set; } = false;

    // إجمالي المبلغ
    [Required]
    [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "Amount يجب أن يكون بين 0 و 999999999999.99.")]
    public decimal Amount { get; set; }

    // المتبقي للدفع
    [Required]
    [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "AmountDue يجب أن يكون بين 0 و 999999999999.99.")]
    public decimal AmountDue { get; set; }

    // تاريخ الدفع (مطلوب فقط لو IsPaid = true)
    [DataType(DataType.Date)]
    public DateTime? PaymentDate { get; set; }

    // تاريخ الاستحقاق
    [Required]
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }

    // تاريخ الانقضاء
    [Required]
    [DataType(DataType.Date)]
    public DateTime ExpiryDate { get; set; }

    // البنك
    [Required(ErrorMessage = "FkBankId مطلوب.")]
    [Range(1, int.MaxValue, ErrorMessage = "FkBankId يجب أن يكون ≥ 1.")]
    public int FkBankId { get; set; }

    // ملاحظات
    [StringLength(1000, ErrorMessage = "Note الحد الأقصى {1} حرفاً.")]
    public string? Note { get; set; }

    // حساب الفاتورة (IBAN شائعًا حتى 34 حرفًا)
    [Required(ErrorMessage = "InvoiceAccount مطلوب.")]
    [StringLength(34, MinimumLength = 8, ErrorMessage = "InvoiceAccount يجب أن يكون بين {2} و {1} حرفاً.")]
    [RegularExpression(@"^[A-Z]{2}\d{2}[A-Z0-9]{8,30}$", ErrorMessage = "صيغة IBAN غير صحيحة.")]
    public string InvoiceAccount { get; set; } = null!;

    public static implicit operator InvoiceModel?(Invoice? v)
    {
        throw new NotImplementedException();
    }
}
