using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByRequestNumber;

internal sealed class GetCapabilitiesHeadquarterByRequestNumberHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper
) : IRequestHandler<GetCapabilitiesHeadquarterByRequestNumberQuery, ApiResponse<ReadCapabilitiesHeadquarterModel>>
{
    public async Task<ApiResponse<ReadCapabilitiesHeadquarterModel>> Handle(
        GetCapabilitiesHeadquarterByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var capabilitiesHeadquarter = await capabilitiesHeadquarterRepository.GetByRequestNumberAsync(
            request.RequestNumber,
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
