using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.PaginateCapabilitiesHeadquarters;

internal sealed class ListCapabilitiesHeadquarterHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IHallRepository hallRepository
) : IRequestHandler<ListCapabilitiesHeadquartersQuery, IEnumerable<ListCapabilitiesHeadquartersModel>>
{
    public async Task<IEnumerable<ListCapabilitiesHeadquartersModel>> Handle(
        ListCapabilitiesHeadquartersQuery request,
        CancellationToken cancellationToken
    )
    {
        // TODO: need to appy pagination for large data sets | need leader decision | written by: Ahmed Adel Bashas

        // var totalCount = await capabilitiesHeadquarterRepository.CountAsync(cancellationToken: cancellationToken);
        return await capabilitiesHeadquarterRepository.ListAsync(
            request.PagingAndSortingParams,
            request.CapabilitiesHeadquarterFilterParams,
            cancellationToken
        );
    }
}
