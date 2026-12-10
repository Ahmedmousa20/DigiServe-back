using System.Data;
using AutoMapper;
using core.Models.Orders;
using infra.Repository.Modules.Orders;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.CronJobs.Accounts.LinkedAccountApproved;
using services.Templates.AccountsTemplates.Service;
using static core.Enum.Enum;
using static Core.Enum.StatusEnums;

namespace services.Modules.Accounts.LinkedAccount.Commands.Update;

public sealed class UpdateLinkedAccountHandler(
    IUnitOfWork unitOfWork,
    ILinkedAccountRepository linkedAccountRepository,
    IAccountsTemplatesService accountsTemplatesService,
    IMapper mapper,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<UpdateLinkedAccountCommand, LinkedAccountModel>
{
    public async Task<LinkedAccountModel> Handle(
        UpdateLinkedAccountCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var linkedAccount = await linkedAccountRepository.GetByIdAsync(request.Model.LinkedAccountId);
        linkedAccount.StatusId = request.Model.StatusId;

        if (linkedAccount.StatusId == (int)LinkedAcountStatus.LINKED_ACCOUNT)
        {
            if(linkedAccount.EntityTypeId != (int)EntityTypesEnum.GovernmentalOrganization)
            {
                linkedAccount.StatusId = (int)ApplicationRequestStatus.PendingInvoicePayment;
                await CreateInvoiceAsync(linkedAccount.Id, cancellationToken);
            }
            linkedAccount.EnDocId = await accountsTemplatesService.GenerateAsync(
                (EntityTypesEnum)linkedAccount.EntityTypeId,
                TemplateLanguage.En,
                linkedAccount.Id
            );

            linkedAccount.ArDocId = await accountsTemplatesService.GenerateAsync(
                (EntityTypesEnum)linkedAccount.EntityTypeId,
                TemplateLanguage.Ar,
                linkedAccount.Id
            );
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        //#region cron job for create invoice
        //if (linkedAccount.StatusId == (int)LinkedAcountStatus.LINKED_ACCOUNT)
        //    await CreateInvoiceAsync(linkedAccount.Id, cancellationToken);
        //#endregion

        return mapper.Map<LinkedAccountModel>(linkedAccount);
    }

    async Task CreateInvoiceAsync(int linkedAccountId, CancellationToken cancellationToken = default)
    {
        await LinkedAccountApprovedJob.StartTrigger(
            schedulerFactory,
            new LinkedAccountApprovedJobDate { LinkedAccountId = linkedAccountId }
        );
    }
}
