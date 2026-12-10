using core.Entities.Payments;

namespace core.Models.Payments;

/// <summary>
/// بيانات الفاتورة مع رقم الطلب صاحبها كما يظهر للمستخدم (شاشة تمديد فاتورة منتهية)
/// </summary>
public sealed class InvoiceDetailsModel
{
    public int Id { get; set; }

    // رقم طلب ربط الحساب أو رقم طلب الخدمة
    public string RequestNumber { get; set; } = null!;

    public string InvoiceNumber { get; set; } = null!;

    public bool IsPaid { get; set; }

    public decimal Amount { get; set; }

    public decimal? AmountDue { get; set; }

    public DateTime? PaymentDate { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public int FkBankId { get; set; }

    public string? Note { get; set; }

    public string InvoiceAccount { get; set; } = null!;

    // عند البحث برقم فاتورة قديمة: رقم أحدث فاتورة منتهية للطلب، وهي الوحيدة القابلة للتمديد.
    // فارغ إن كانت الفاتورة المعروضة هي الأحدث.
    public string? NewestExpiredInvoiceNumber { get; set; }

    // رقم الفاتورة السارية للطلب (غير مدفوعة ولم ينقضِ تاريخها) إن وجدت؛ عندها لا يوجد ما يُمدد.
    public string? ValidInvoiceNumber { get; set; }

    public static InvoiceDetailsModel From(Invoice invoice, string requestNumber) =>
        new()
        {
            Id = invoice.Id,
            RequestNumber = requestNumber,
            InvoiceNumber = invoice.InvoiceNumber,
            IsPaid = invoice.IsPaid,
            Amount = invoice.Amount,
            // مؤقتاً: المبلغ المستحق هو قيمة الفاتورة، وتاريخ الاستحقاق هو تاريخ إنشاء الفاتورة
            AmountDue = invoice.Amount,
            PaymentDate = invoice.PaymentDate,
            DueDate = invoice.CreationDate,
            ExpiryDate = invoice.ExpiryDate,
            FkBankId = invoice.FkBankId,
            Note = invoice.Note,
            InvoiceAccount = invoice.InvoiceAccount,
        };
}
