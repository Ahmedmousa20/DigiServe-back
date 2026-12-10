using core.Entities.Payments;

namespace services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;

/// <summary>
/// الفاتورة السارية للطلب (غير مدفوعة ولم ينقضِ تاريخها) مع رقم الطلب كما يظهر للمستخدم
/// </summary>
internal sealed record ValidInvoice(Invoice Invoice, string RequestNumber)
{
    // الفاتورة التي بُحث برقمها عند البحث برقم الفاتورة؛ قد تكون أقدم من Invoice (الفاتورة السارية)
    public Invoice? SearchedInvoice { get; init; }
}
