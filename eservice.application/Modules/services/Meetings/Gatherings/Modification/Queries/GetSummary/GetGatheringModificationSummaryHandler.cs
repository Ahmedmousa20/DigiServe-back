using AutoMapper;
using core.Entities.services;
using core.Models.Services.Meetings.Gatherings.Modification.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetSummary;

internal sealed class GetGatheringModificationSummaryHandler(
    IGatheringModificationRepository gatheringModificationRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository
) : IRequestHandler<GetGatheringModificationSummaryQuery, GatheringModificationSummaryReadModel?>
{
    public async Task<GatheringModificationSummaryReadModel?> Handle(
        GetGatheringModificationSummaryQuery request,
        CancellationToken cancellationToken
    )
    {
        var summary = await gatheringModificationRepository.GetGatheringModificationSummaryAsync(
            request.requestNumber,
            cancellationToken
        );

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            request.requestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        summary.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        var inbox = (
            await applicationInboxRequestRepository.GetWithIncludesAndConditionAsync(
                i => i.RequestNumber == request.requestNumber,
                cancellationToken,
                i => i.Status
            )
        ).FirstOrDefault();

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        summary.Modification.EntityNameAr = entityName.NameAr;
        summary.Modification.EntityNameEn = entityName.NameEn;
        return summary;
    }
}
