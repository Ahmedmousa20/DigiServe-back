using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using Infrastructure.Interfaces;
using MediatR;
using services.Templates.AccountsTemplates.Service;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByLinkedAccountId;

internal sealed class GetCapabilitiesHeadquarterByLinkedAccountIdHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper,
    IAccountsTemplatesService accountsTemplatesService
) : IRequestHandler<GetCapabilitiesHeadquarterByLinkedAccountIdQuery, ApiResponse<ReadCapabilitiesHeadquarterModel>>
{
    public async Task<ApiResponse<ReadCapabilitiesHeadquarterModel>> Handle(
        GetCapabilitiesHeadquarterByLinkedAccountIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var capabilitiesHeadquarter = await capabilitiesHeadquarterRepository.GetByLinkedAccountIdAsync(
            request.LinkedAccountId,
            cancellationToken
        );

        var invoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == capabilitiesHeadquarter.LinkedAccount.RequestId
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        var model = mapper.Map<ReadCapabilitiesHeadquarterModel>(capabilitiesHeadquarter);

        model.LinkedAccount.Invoice = mapper.Map<InvoiceModel>(invoice);

        return new() { Data = model };
    }
}
