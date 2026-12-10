using AutoMapper;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using static Core.Enum.StatusEnums;

namespace services.Modules.Payments.Invoices.Commands.PayForLinkedAccount;

internal sealed class PayForLinkedAccountHandler(
    IInvoiceRepository invoiceRepository,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    ISchedulerFactory schedulerFactory,
    ILinkedAccountRepository linkedAccountRepository
) : IRequestHandler<PayForLinkedAccountCommand, ApiResponse<InvoiceModel>>
{
    public async Task<ApiResponse<InvoiceModel>> Handle(
        PayForLinkedAccountCommand request,
        CancellationToken cancellationToken
    )
    {
        var invoice = await invoiceRepository.GetNotPaidBillByBillNoAsync(request.Model.RequestId, cancellationToken);

        var linkedAccount = await linkedAccountRepository.FindByConditionAsync(
            x => x.RequestId == invoice.FKRequestId,
            cancellationToken
        );

        if (invoice.Amount != decimal.Parse(request.Model.Amount))
        {
            return new() { Data = mapper.Map<InvoiceModel>(invoice) };
        }

        invoice.PaymentDate = DateTime.UtcNow;
        invoice.IsPaid = true;

        invoiceRepository.Update(invoice);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        linkedAccount.StatusId = (int)LinkedAcountStatus.LINKED_ACCOUNT;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new() { Data = mapper.Map<InvoiceModel>(invoice) };
    }
}
