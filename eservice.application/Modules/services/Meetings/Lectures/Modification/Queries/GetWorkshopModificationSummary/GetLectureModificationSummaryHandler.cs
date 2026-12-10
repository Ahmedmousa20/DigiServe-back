using AutoMapper;
using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetLectureModificationSummary;

internal sealed class GetLectureModificationSummaryHandler(
    ILectureModificationRepository _LectureModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetLectureModificationSummaryQuery, LectureModificationSummaryReadModel?>
{
    public async Task<LectureModificationSummaryReadModel?> Handle(
        GetLectureModificationSummaryQuery request,
        CancellationToken cancellationToken
    )
    {
        var result = await _LectureModificationRepository.GetLectureModificationSummaryAsync(
            request.requestNumber,
            cancellationToken
        );
        if (result is null)
            return null;

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            request.requestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        result.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        if (result.Modification.ApplicationInbox is { FkLinkedAccountId: int linkedAccountId } inbox)
        {
            var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
                inbox.EntityTypeId,
                linkedAccountId,
                cancellationToken
            );

            result.Modification.EntityNameAr = entityName.NameAr;
            result.Modification.EntityNameEn = entityName.NameEn;
        }

        return result;
    }
}
