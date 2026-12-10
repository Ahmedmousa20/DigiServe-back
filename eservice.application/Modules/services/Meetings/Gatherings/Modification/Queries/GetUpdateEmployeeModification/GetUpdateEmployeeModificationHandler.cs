using AutoMapper;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetUpdateEmployeeModification;

/// <summary>
/// Handles retrieving the gathering update data for modification.
/// </summary>
internal sealed class GetUpdateEmployeeModificationHandler(
    IGatheringModificationRepository gatheringRepository,
    IMapper mapper
) : IRequestHandler<GetUpdateEmployeeModificationQuery, UpdateEmployeeModification?>
{
    public async Task<UpdateEmployeeModification?> Handle(
        GetUpdateEmployeeModificationQuery request,
        CancellationToken cancellationToken
    )
    {
        var entity = await gatheringRepository.GetUpdateEmployeeModificationAsync(request.Id, cancellationToken);

        var result = mapper.Map<UpdateEmployeeModification>(entity);

        return result;
    }
}
