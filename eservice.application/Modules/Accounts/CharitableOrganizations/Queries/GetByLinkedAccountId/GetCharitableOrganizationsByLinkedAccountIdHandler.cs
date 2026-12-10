using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using Infrastructure.Interfaces;
using MediatR;
using services.Templates.AccountsTemplates.Service;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.GetByLinkedAccountId;

internal sealed class GetCharitableOrganizationsByLinkedAccountIdHandler(
    ICharitableOrganizationsRepository charitableOrganizationsRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper,
    IAccountsTemplatesService accountsTemplatesService
)
    : IRequestHandler<
        GetCharitableOrganizationsByLinkedAccountIdQuery,
        ApiResponse<ReadCharitableOrganizationsModel>
    >
{
    public async Task<ApiResponse<ReadCharitableOrganizationsModel>> Handle(
        GetCharitableOrganizationsByLinkedAccountIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var CharitableOrganization =
            await charitableOrganizationsRepository.GetByLinkedAccountIdAsync(
                request.LinkedAccountId,
                cancellationToken
            );

        var invoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == CharitableOrganization.LinkedAccount.RequestId
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        var model = mapper.Map<ReadCharitableOrganizationsModel>(
            CharitableOrganization
        );

        model.LinkedAccount.Invoice = mapper.Map<InvoiceModel>(invoice);

        return new() { Data = model };
    }
}
