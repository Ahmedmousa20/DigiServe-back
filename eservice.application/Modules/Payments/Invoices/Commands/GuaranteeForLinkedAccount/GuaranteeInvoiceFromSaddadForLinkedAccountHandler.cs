using core.Extensions;
using eservice.integration.Sadad.Tahseel.Models;
using eservice.integration.Sadad.Tahseel.Service;
using eservice.integration.SMS.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Payments.AccountPrices;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.CronJobs.Accounts.InvoicePaymentExpiration;
using Services.Logging;

namespace services.Modules.Payments.Invoices.Commands.GuaranteeForLinkedAccount;

internal sealed class GuaranteeInvoiceFromSaddadForLinkedAccountHandler(
    ILinkedAccountRepository linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IInvoiceRepository invoiceRepository,
    IAccountPriceRepository accountPriceRepository,
    ITahseelPaymentGateway tahseelPaymentGateway,
    IUserProfileRepository userProfileRepository,
    ISMSService sMSService,
    ISchedulerFactory schedulerFactory,
    IExceptionLoggingService exceptionLoggingService
) : IRequestHandler<GuaranteeInvoiceFromSaddadForLinkedAccountCommand>
{
    public async Task Handle(
        GuaranteeInvoiceFromSaddadForLinkedAccountCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await linkedAccountRepository.FindByConditionAsync(
            x => x.Id == request.LinkedAccountId,
            cancellationToken
        );

        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == linkedAccount.UserProfileId,
            cancellationToken
        );
        var invoice = await invoiceRepository.FindByConditionAsync(x => x.Id == request.InvoiceId, cancellationToken);
        var result = await tahseelPaymentGateway.SendInvoiceAsync(
            new SendInvoiceTahseelRequestModel(
                userProfile.NationalId,
                Convert.ToDouble(invoice.Amount),
                invoice.InvoiceNumber,
                linkedAccount.RequestNumber
            )
        );

        if (result.Data.HasValue() && !result.Error.HasValue())
        {
            await sMSService.SendAsync(
                userProfile.PhoneNumber,
                $"تم انشاء الفاتورة رقم {invoice.InvoiceNumber} لربط الحساب رقم {linkedAccount.RequestNumber}"
            );

            #region cron job
            await LinkedAccountInvoiceExpirationJob.StartTrigger(schedulerFactory, new() { InvoiceId = invoice.Id });
            #endregion
        }
        else
        {
            var tahseelException = new InvalidOperationException(
                $"Tahseel invoice creation failed. "
                    + $"InvoiceNumber: {invoice.InvoiceNumber}, "
                    + $"RequestNumber: {linkedAccount.RequestNumber}, "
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
}
