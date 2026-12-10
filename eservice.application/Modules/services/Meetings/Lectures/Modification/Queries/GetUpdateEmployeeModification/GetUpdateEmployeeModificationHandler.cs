using AutoMapper;
using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetUpdateEmployeeModification;

/// <summary>
/// Handles retrieving the Lecture update data for modification.
/// </summary>
internal sealed class GetUpdateEmployeeModificationHandler(
    ILectureModificationRepository LectureRepository,
    IMapper mapper
) : IRequestHandler<GetUpdateEmployeeModificationQuery, UpdateEmployeeModification?>
{
    public async Task<UpdateEmployeeModification?> Handle(
        GetUpdateEmployeeModificationQuery request,
        CancellationToken cancellationToken
    )
    {
        var entity = await LectureRepository.GetUpdateEmployeeModificationAsync(request.Id, cancellationToken);

        var result = mapper.Map<UpdateEmployeeModification>(entity);

        return result;
    }
}
