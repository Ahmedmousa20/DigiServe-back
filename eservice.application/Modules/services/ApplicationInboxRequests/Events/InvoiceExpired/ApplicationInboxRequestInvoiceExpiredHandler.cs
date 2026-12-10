using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Events.InvoiceExpired;

internal sealed class ApplicationInboxRequestInvoiceExpiredHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IInvoiceRepository invoiceRepository
) : INotificationHandler<ApplicationInboxRequestInvoiceExpiredEvent>
{
    public async Task Handle(
        ApplicationInboxRequestInvoiceExpiredEvent notification,
        CancellationToken cancellationToken
    )
    {
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.Id == notification.InvoiceId && !x.IsPaid,
            cancellationToken
        );

        if (invoice == null)
        {
            return;
        }

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == invoice.FKRequestId,
            cancellationToken
        );

        var status = await statusRepository.FindByConditionAsync(
            x => x.Id == (int)ApplicationRequestStatus.RequestClosedPaymentInvoiceExpired,
            cancellationToken
        );
        inbox.FKStatusId = status.Id;
        inbox.StatusNameEn = status.Name;
        inbox.StatusNameAr = status.NameAr;

        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
