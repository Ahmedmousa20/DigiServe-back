using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.Accounts.LinkedAccounts.Events.InvoiceExpired;

internal sealed class LinkedAccountInvoiceExpiredHandler(
    IUnitOfWork unitOfWork,
    IStatusRepository statusRepository,
    IInvoiceRepository invoiceRepository,
    ILinkedAccountRepository linkedAccountRepository
) : INotificationHandler<LinkedAccountInvoiceExpiredEvent>
{
    public async Task Handle(LinkedAccountInvoiceExpiredEvent notification, CancellationToken cancellationToken)
    {
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.Id == notification.InvoiceId && !x.IsPaid,
            cancellationToken
        );

        if (invoice == null)
            return;

        var LinkedAccount = await linkedAccountRepository.FindByConditionAsync(
            x => x.RequestId == invoice.FKRequestId,
            cancellationToken
        );

        var status = await statusRepository.FindByConditionAsync(
            x => x.Id == (int)ApplicationRequestStatus.RequestClosedPaymentInvoiceExpired,
            cancellationToken
        );

        LinkedAccount.StatusId = status.Id;

        linkedAccountRepository.Update(LinkedAccount);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
