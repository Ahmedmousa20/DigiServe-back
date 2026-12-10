using core.Entities.Payments;
using core.Extensions;
using eservice.integration.Sadad.Tahseel.Service;
using eservice.integration.SMS.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Payments.AccountPrices;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.CronJobs.Accounts.PersistInvoiceForLinkedAccount;

namespace services.Modules.Payments.Invoices.Commands.CreateForLinkedAccount;

internal sealed class CreateInvoiceForLinkedAccountHandler(
    ILinkedAccountRepository linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IInvoiceRepository invoiceRepository,
    IAccountPriceRepository accountPriceRepository,
    ITahseelPaymentGateway tahseelPaymentGateway,
    IUserProfileRepository userProfileRepository,
    ISMSService sMSService,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<CreateInvoiceForLinkedAccountCommand>
{
    public async Task Handle(CreateInvoiceForLinkedAccountCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await linkedAccountRepository.FindByConditionAsync(
            x => x.Id == request.LinkedAccountId,
            cancellationToken
        );

        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == linkedAccount.UserProfileId,
            cancellationToken
        );
        var accountPrice = await accountPriceRepository.FindByConditionAsync(
            x => x.FkEntityTypeId == linkedAccount.EntityTypeId,
            cancellationToken
        );
        var lastInvoiceNumber = await invoiceRepository.GetLastInvoiceNumberAsync(cancellationToken);
        var invoice = new Invoice
        {
            IsPaid = false,
            FKRequestId = linkedAccount.RequestId,
            Amount = accountPrice?.Price is not null ? Convert.ToDecimal(accountPrice?.Price) : 0,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            InvoiceAccount = string.Concat(Guid.NewGuid().ToString().Take(15)),
            InvoiceNumber = InvoiceNumberGenerator.GenerateNextInvoiceNumber(lastInvoiceNumber),
            FkBankId = 30,
        };

        await invoiceRepository.AddAsync(invoice, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region cronJob
        await GuaranteeInvoiceFromSaddadForLinkedAccountJob.StartTrigger(
            schedulerFactory,
            new() { InvoiceId = invoice.Id, LinkedAccoountId = linkedAccount.Id }
        );
        #endregion
    }
}
