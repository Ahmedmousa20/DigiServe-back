using AutoMapper;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Queries.GetUpdateEmployeeModification;

/// <summary>
/// Handles retrieving the workshop update data for modification.
/// </summary>
internal sealed class GetUpdateEmployeeModificationHandler(
    IInternshipModificationRepository internshipRepository,
    IMapper mapper
) : IRequestHandler<GetUpdateEmployeeModificationQuery, UpdateEmployeeModification?>
{
    public async Task<UpdateEmployeeModification?> Handle(
        GetUpdateEmployeeModificationQuery request,
        CancellationToken cancellationToken
    )
    {
        var entity = await internshipRepository.GetUpdateEmployeeModificationAsync(request.Id, cancellationToken);

        var result = mapper.Map<UpdateEmployeeModification>(entity);

        return result;
    }
}
