using AutoMapper;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using MediatR;

namespace services.Modules.Accounts.Halls.Queries.Paginate;

internal sealed class ListHallsHandler(IHallRepository hallRepository, IMapper mapper)
    : IRequestHandler<ListHallsQuery, IEnumerable<HallModel>>
{
    public async Task<IEnumerable<HallModel>> Handle(ListHallsQuery request, CancellationToken cancellationToken)
    {
        // TODO: need to appy pagination for large data sets | need leader decision | written by: Ahmed Adel Bashas

        //var totalCount = await hallRepository.CountAsync(
        //    x =>
        //        request.HallFilterParams.LocationId.HasValue
        //            ? x.FKCapabilitiesHeadquarterId == request.HallFilterParams.LocationId.Value
        //            : true,
        //    cancellationToken
        //);

        var halls = await hallRepository.PaginateAsync(
            request.PagingAndSortingParams,
            request.HallFilterParams,
            cancellationToken
        );

        return mapper.Map<List<HallModel>>(halls);
    }
}
