using AutoMapper;
using core.Models.Orders;
using infra.Repository.Modules.Orders;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using services.Templates.AccountsTemplates.Service;
using static core.Enum.Enum;

namespace services.Modules.Accounts.LinkedAccounts.Commands.GenerateLinkedAccountDocId;

public class GenerateLinkedAccountDocIdHandler(
    IUnitOfWork unitOfWork,
    ILinkedAccountRepository linkedAccountRepository,
    IAccountsTemplatesService accountsTemplatesService,
    IMapper mapper,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<GenerateLinkedAccountDocIdCommand, LinkedAccountModel>
{
    public async Task<LinkedAccountModel> Handle(
        GenerateLinkedAccountDocIdCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await linkedAccountRepository.GetByIdAsync(request.linkedAccountId);

        if (linkedAccount.ArDocId is null)
        {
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

        return mapper.Map<LinkedAccountModel>(linkedAccount);
    }
}
