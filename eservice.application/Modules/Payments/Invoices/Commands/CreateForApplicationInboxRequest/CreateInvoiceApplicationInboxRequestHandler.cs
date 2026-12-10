using core.Entities.Payments;
using core.Extensions;
using eservice.integration.Sadad.Tahseel.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Payments.ServicePrices;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs.GuaranteeInvoiceForLinkedAccount;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;
using static core.Enum.Enum;

namespace services.Modules.Payments.Invoices.Commands.CreateForApplicationInboxRequest;

internal sealed class CreateInvoiceApplicationInboxRequestHandler(
    IInvoiceRepository invoiceRepository,
    IUnitOfWork unitOfWork,
    IServicePriceRepository servicePriceRepository,
    IInvoiceFeeStrategyFactory invoiceFeeStrategyFactory,
    ISchedulerFactory schedulerFactory,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    ITahseelPaymentGateway tahseelPaymentGateway
) : IRequestHandler<CreateInvoiceApplicationInboxRequestCommand>
{
    public async Task Handle(CreateInvoiceApplicationInboxRequestCommand request, CancellationToken cancellationToken)
    {
        //if (await invoiceRepository.AnyAsync(x => x.FKRequestId == request.RequestNumber))
        //    return;

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == inbox.CreationUserId,
            cancellationToken
        );

        ServicePrice? servicePrice = null;
        if (request.ServiceType is ServiceType.Forum or ServiceType.Conference or ServiceType.Seminar)
            servicePrice = await servicePriceRepository.GetByServiceTypeAsync(
                request.ServiceType,
                inbox.IsLocalEvent,
                cancellationToken
            );
        else
            servicePrice = await servicePriceRepository.FindByConditionAsync(
                x => x.FkServiceId == (int)request.ServiceType,
                cancellationToken
            );

        var strategy = invoiceFeeStrategyFactory.Get(request.ProcessType);
        var amount = await strategy.CalculateAsync(
            new InvoiceCalculationRequest
            {
                RequestNumber = request.RequestNumber,
                ProcessType = request.ProcessType,
                ServiceType = request.ServiceType,
                ServicePrice = servicePrice,
                IsEventHeldOnSeparateDays = request.IsEventHeldOnSeparateDays,
                IsDateChanged = request.IsDateChanged,
                IsPlaceChanged = request.IsPlaceChanged,
                IssueDateGregorian = inbox.IssueDateGregorian,
                DueDateGregorian = inbox.DueDateGregorian,
            },
            cancellationToken
        );
        var lastInvoiceNumber = await invoiceRepository.GetLastInvoiceNumberAsync(cancellationToken);
        var invoice = new Invoice
        {
            FKRequestId = request.RequestNumber,
            Amount = Convert.ToDecimal(amount),
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            InvoiceAccount = string.Concat(Guid.NewGuid().ToString().Take(15)),
            IsPaid = false,
            ServiceType = (int)request.ServiceType,
            Note = request.RequestNumber,
            InvoiceNumber = InvoiceNumberGenerator.GenerateNextInvoiceNumber(lastInvoiceNumber),
            FkBankId = 30,
        };

        await invoiceRepository.AddAsync(invoice, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region cronjob
        await GuaranteeInvoiceFromSaddadForApplicationInboxRequestJob.StartTrigger(
            schedulerFactory,
            new() { InvoiceId = invoice.Id, ApplicationInboxRequestId = inbox.Id }
        );
        #endregion
    }
}
