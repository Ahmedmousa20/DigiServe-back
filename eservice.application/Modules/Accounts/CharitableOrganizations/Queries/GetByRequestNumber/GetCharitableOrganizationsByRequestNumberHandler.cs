using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.GetByRequestNumber;

internal sealed class GetCharitableOrganizationsByRequestNumberHandler(
    ICharitableOrganizationsRepository charitableOrganizationsRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper
) : IRequestHandler<GetCharitableOrganizationsByRequestNumberQuery, ApiResponse<ReadCharitableOrganizationsModel>>
{
    public async Task<ApiResponse<ReadCharitableOrganizationsModel>> Handle(
        GetCharitableOrganizationsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var charitableOrganization = await charitableOrganizationsRepository.GetByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        var invoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == charitableOrganization.LinkedAccount.RequestId
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        var model = mapper.Map<ReadCharitableOrganizationsModel>(charitableOrganization);

        model.LinkedAccount.Invoice = mapper.Map<InvoiceModel>(invoice);

        return new() { Data = model };
    }
}
