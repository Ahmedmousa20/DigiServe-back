using core.Extensions;
using eservice.integration.Sadad.Tahseel.Models;
using eservice.integration.Sadad.Tahseel.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Payments.AccountPrices;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs.InvoicePaymentExpiration;
using Services.Logging;

namespace services.Modules.Payments.Invoices.Commands.GuaranteeForApplicationInboxRequest;

internal sealed class GuaranteeInvoiceFromSaddadForApplicationInboxRequestHandler(
    ILinkedAccountRepository linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IInvoiceRepository invoiceRepository,
    IAccountPriceRepository accountPriceRepository,
    ITahseelPaymentGateway tahseelPaymentGateway,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ISchedulerFactory schedulerFactory,
    IExceptionLoggingService exceptionLoggingService
) : IRequestHandler<GuaranteeInvoiceFromSaddadForApplicationInboxRequestCommand>
{
    public async Task Handle(
        GuaranteeInvoiceFromSaddadForApplicationInboxRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.Id == request.ApplicationInboxRequestId,
            cancellationToken
        );

        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == inbox.CreationUserId,
            cancellationToken
        );

        var invoice = await invoiceRepository.FindByConditionAsync(x => x.Id == request.InvoiceId, cancellationToken);

        try
        {
            var result = await tahseelPaymentGateway.SendInvoiceAsync(
                new SendInvoiceTahseelRequestModel(
                    userProfile.NationalId,
                    Convert.ToDouble(invoice.Amount),
                    invoice.InvoiceNumber,
                    inbox.ApplicationNumber
                )
            );

            if (result.Data.HasValue() && !result.Error.HasValue())
            {
                #region cron job
                await ApplicationInboxRequestInvoiceExpirationJob.StartTrigger(
                    schedulerFactory,
                    new() { InvoiceId = invoice.Id }
                );
                #endregion
            }
            else
            {
                var tahseelException = new InvalidOperationException(
                    $"Tahseel invoice creation failed. "
                        + $"InvoiceNumber: {invoice.InvoiceNumber}, "
                        + $"InvoiceAmount: {invoice.Amount}, "
                        + $"ApplicationNumber: {inbox.ApplicationNumber}, "
                        + $"Error: {result.Error?.Message ?? result.Error?.MessageKey ?? "Unknown Tahseel error"}"
                );

                await exceptionLoggingService.LogExceptionAsync(tahseelException, "Tahseel/SendInvoice");

                // لا نحذف الفاتورة: الحذف كان يُرجع الترقيم للخلف فيُعاد استخدام رقم سبق إرساله
                // لسداد، فيرجع الخطأ E201162 (Duplicate billing account).
                invoice.IsTahseelFailed = true;

                invoiceRepository.Update(invoice);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            var tahseelException = new InvalidOperationException(
                $"Tahseel invoice creation failed. "
                    + $"InvoiceNumber: {invoice.InvoiceNumber}, "
                    + $"InvoiceAmount: {invoice.Amount}, "
                    + $"ApplicationNumber: {inbox.ApplicationNumber}, "
                    + $"Error: {ex?.Message ?? ex?.Message ?? "Unknown Tahseel error"}"
            );

            await exceptionLoggingService.LogExceptionAsync(tahseelException, "Tahseel/SendInvoice");
        }
    }
}
