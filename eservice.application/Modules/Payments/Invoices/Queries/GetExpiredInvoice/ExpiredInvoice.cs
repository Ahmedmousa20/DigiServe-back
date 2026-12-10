using core.Entities.Accounts;
using core.Entities.Payments;
using core.Entities.services;

namespace services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;

/// <summary>
/// فاتورة منتهية قابلة للتمديد مع الطلب صاحبها (طلب ربط حساب أو طلب خدمة)
/// </summary>
internal sealed record ExpiredInvoice(Invoice Invoice, LinkedAccount? LinkedAccount, ApplicationInboxRequest? Inbox)
{
    // رقم الطلب كما يظهر للمستخدم
    public string RequestNumber => LinkedAccount?.RequestNumber ?? Inbox!.ApplicationNumber;

    // الفاتورة التي بُحث برقمها عند البحث برقم الفاتورة؛ قد تكون أقدم من Invoice (أحدث فاتورة للطلب)
    public Invoice? SearchedInvoice { get; init; }
}
