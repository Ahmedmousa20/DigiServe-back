using AutoMapper;
using core.Entities.Accounts;
using core.Models.Payments;
using Core.SharedModels.Response;
using eservice.integration.SMS.Service;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Templates;
using static core.Enum.Enum;
using static services.CronJobs.ApplicationInboxRequests.Jobs.ApplicationInboxRequestFeesPaidJob;

namespace services.Modules.Payments.Invoices.Commands.PayForApplicationInboxRequest;

internal sealed class PayInvoiceForApplicationInboxRequestHandler(
    IInvoiceRepository invoiceRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ISchedulerFactory schedulerFactory,
    IMapper mapper,
    IUnitOfWork unitOfWork,
    IGenericRepository<LinkedAccount> linkedAccountRepository,
    SMSTemplates sMSTemplates,
    ISMSService sMSService
) : IRequestHandler<PayInvoiceForApplicationInboxRequestCommand, ApiResponse<InvoiceModel>>
{
    public async Task<ApiResponse<InvoiceModel>> Handle(
        PayInvoiceForApplicationInboxRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        #region logic
      
        var invoice = await invoiceRepository.GetNotPaidBillByBillNoAsync(request.Model.RequestId, cancellationToken);

        var inboxProcessInstanceId = await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
          invoice.FKRequestId,
          cancellationToken
      );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == invoice.FKRequestId,
            cancellationToken
        );

        if (invoice is null)
        {
            return new();
        }

        if (invoice.Amount != decimal.Parse(request.Model.Amount))
        {
            return new() { Data = mapper.Map<InvoiceModel>(invoice) };
        }

        invoice.PaymentDate = DateTime.UtcNow;
        invoice.IsPaid = true;
        invoiceRepository.Update(invoice);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        //var message = await sMSTemplates.GenerateApplicantSMSContentAsync(inbox, feesPaid: true);
        //var linkedAccount = await linkedAccountRepository.GetByFilterAsync(l => l.Id == inbox.FkLinkedAccountId, cancellationToken);
        //if (message != string.Empty)
        //    await sMSService.SendAsync(linkedAccount.PhoneNumber, message,cancellationToken);
        #endregion

        #region workflow
        await workflowService.FireMessageAsync(
            new() { MessageType = FlowableMessage.PaymentCompleted, ProcessInstanceId = inboxProcessInstanceId },
            cancellationToken
        );
        #endregion

        #region cronjob
        await ApplicationInboxRequestFeesPaidJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestFeesPaidJobData()
            {
                RequestNumber = invoice.FKRequestId,
                Fees = Convert.ToDouble(invoice.Amount),
            }
        );
        #endregion

        #region response
        return new() { Data = mapper.Map<InvoiceModel>(invoice) };
        #endregion
    }
}
