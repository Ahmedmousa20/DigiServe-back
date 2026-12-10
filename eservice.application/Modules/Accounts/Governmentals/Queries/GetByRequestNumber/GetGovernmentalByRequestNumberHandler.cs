using AutoMapper;
using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Governmentals;
using MediatR;

namespace services.Modules.Accounts.Governmentals.Queries.GetByRequestNumber;

internal sealed class GetGovernmentalByRequestNumberHandler(
    IGovernmentalRepository governmentalRepository,
    IMapper mapper
) : IRequestHandler<GetGovernmentalByRequestNumberQuery, ApiResponse<ReadGovernmentalModel>>
{
    public async Task<ApiResponse<ReadGovernmentalModel>> Handle(
        GetGovernmentalByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var governmental = await governmentalRepository.GetByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        return new() { Data = mapper.Map<ReadGovernmentalModel>(governmental) };
    }
}
