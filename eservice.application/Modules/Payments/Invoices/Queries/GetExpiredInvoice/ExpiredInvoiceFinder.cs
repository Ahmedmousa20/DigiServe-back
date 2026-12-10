using core.Entities.Accounts;
using core.Entities.Payments;
using core.Entities.services;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Services.ApplicationRequests;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;

internal sealed class ExpiredInvoiceFinder(
    IInvoiceRepository invoiceRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
)
{
    public async Task<ExpiredInvoice?> FindAsync(
        ExpiredInvoiceSearchBy searchBy,
        string value,
        CancellationToken cancellationToken
    )
    {
        var (linkedAccount, inbox, searchedInvoice) = await FindRequestAsync(searchBy, value, cancellationToken);

        var requestId = linkedAccount?.RequestId ?? inbox?.RequestNumber;
        var statusId = linkedAccount?.StatusId ?? inbox?.FKStatusId;

        // التمديد متاح فقط للطلبات المغلقة لانتهاء فاتورة السداد
        if (requestId is null || statusId != (int)ApplicationRequestStatus.RequestClosedPaymentInvoiceExpired)
            return null;

        // قد يكون للطلب أكثر من فاتورة: المعتمد هو الأحدث
        var latestInvoice = await invoiceRepository.GetLastInvoiceByRequestIdAsync(requestId, cancellationToken);
        if (latestInvoice is null || latestInvoice.IsPaid)
            return null;

        return new ExpiredInvoice(latestInvoice, linkedAccount, inbox) { SearchedInvoice = searchedInvoice };
    }

    /// <summary>
    /// الفاتورة السارية للطلب: أحدث فاتورة له، غير مدفوعة ولم ينقضِ تاريخها،
    /// والطلب بانتظار سداد الفاتورة. هذه الفاتورة لا تُمدد.
    /// </summary>
    public async Task<ValidInvoice?> FindValidAsync(
        ExpiredInvoiceSearchBy searchBy,
        string value,
        CancellationToken cancellationToken
    )
    {
        var (linkedAccount, inbox, searchedInvoice) = await FindRequestAsync(searchBy, value, cancellationToken);

        var requestId = linkedAccount?.RequestId ?? inbox?.RequestNumber;
        var statusId = linkedAccount?.StatusId ?? inbox?.FKStatusId;

        // الفاتورة السارية تكون فقط لطلب بانتظار سداد الفاتورة
        if (requestId is null || statusId != (int)ApplicationRequestStatus.PendingInvoicePayment)
            return null;

        var latestInvoice = await invoiceRepository.GetLastInvoiceByRequestIdAsync(requestId, cancellationToken);
        if (latestInvoice is null || latestInvoice.IsPaid)
            return null;

        if (latestInvoice.ExpiryDate.HasValue && latestInvoice.ExpiryDate <= DateTime.UtcNow)
            return null;

        var requestNumber = linkedAccount?.RequestNumber ?? inbox!.ApplicationNumber;

        return new ValidInvoice(latestInvoice, requestNumber) { SearchedInvoice = searchedInvoice };
    }

    // يحدد الطلب صاحب الفاتورة (طلب ربط حساب أو طلب خدمة)، ومعه الفاتورة التي بُحث برقمها عند البحث برقم الفاتورة
    private async Task<(
        LinkedAccount? LinkedAccount,
        ApplicationInboxRequest? Inbox,
        Invoice? SearchedInvoice
    )> FindRequestAsync(ExpiredInvoiceSearchBy searchBy, string value, CancellationToken cancellationToken)
    {
        LinkedAccount? linkedAccount = null;
        ApplicationInboxRequest? inbox = null;
        Invoice? searchedInvoice = null;

        switch (searchBy)
        {
            case ExpiredInvoiceSearchBy.LinkedAccountRequestNumber:
                linkedAccount = await linkedAccountRepository.FindByConditionAsync(
                    x => x.RequestNumber == value,
                    cancellationToken
                );
                break;

            // البحث برقم طلب الخدمة موقوف مؤقتاً
            //case ExpiredInvoiceSearchBy.ServiceRequestNumber:
            //    inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            //        x => x.RequestNumber == value || x.ApplicationNumber == value,
            //        cancellationToken
            //    );
            //    break;

            case ExpiredInvoiceSearchBy.InvoiceNumber:
                var invoice = await invoiceRepository.GetByBillNoAsync(value, cancellationToken);
                if (invoice is null)
                    return (null, null, null);

                searchedInvoice = invoice;

                // FKRequestId بصيغة GUID يعني طلب ربط حساب، وغير ذلك فهو رقم طلب خدمة (MEET.., CNG.., INFO..)
                if (Guid.TryParse(invoice.FKRequestId, out _))
                    linkedAccount = await linkedAccountRepository.FindByConditionAsync(
                        x => x.RequestId == invoice.FKRequestId,
                        cancellationToken
                    );

                if (linkedAccount is null)
                    inbox = await applicationInboxRequestRepository.FindByConditionAsync(
                        x => x.RequestNumber == invoice.FKRequestId,
                        cancellationToken
                    );
                break;
        }

        return (linkedAccount, inbox, searchedInvoice);
    }
}
