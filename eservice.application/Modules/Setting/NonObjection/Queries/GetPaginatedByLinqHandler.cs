using AutoMapper;
using core.Models.Setting;
using Core.SharedModels.Response;
using infra.Repository.Modules.Setting.NonObjection;
using MediatR;

namespace services.Modules.Setting.NonObjection.Queries;

public class GetPaginatedByLinqHandler(INonObjectionRepository nonObjectionRepository, IMapper mapper)
    : IRequestHandler<GetPaginatedByLinqQuery, PaginatedResult<NonObjectionModel>>
{
    async Task<PaginatedResult<NonObjectionModel>> IRequestHandler<
        GetPaginatedByLinqQuery,
        PaginatedResult<NonObjectionModel>
    >.Handle(GetPaginatedByLinqQuery request, CancellationToken cancellationToken)
    {
        var data = await nonObjectionRepository.GetAllNonObjectionByLinqAsync(
            request.PagingAndSortingParams,
            request.Filter,
            cancellationToken
        );
        return data;
    }
}
