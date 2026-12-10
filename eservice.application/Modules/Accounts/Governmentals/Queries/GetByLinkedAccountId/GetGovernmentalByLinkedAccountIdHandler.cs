using AutoMapper;
using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Governmentals;
using MediatR;

namespace services.Modules.Accounts.Governmentals.Queries.GetByLinkedAccountId;

internal sealed class GetGovernmentalByLinkedAccountIdHandler(
    IGovernmentalRepository governmentalRepository,
    IMapper mapper
) : IRequestHandler<GetGovernmentalByLinkedAccountIdQuery, ApiResponse<ReadGovernmentalModel>>
{
    public async Task<ApiResponse<ReadGovernmentalModel>> Handle(
        GetGovernmentalByLinkedAccountIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var governmental = await governmentalRepository.GetByLinkedAccountIdAsync(
            request.LinkedAccountId,
            cancellationToken
        );
        var speakerModel = mapper.Map<ReadGovernmentalModel>(governmental);
        return new() { Data = speakerModel };
    }
}
