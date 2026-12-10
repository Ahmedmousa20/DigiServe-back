using AutoMapper;
using core.Entities.services;
using core.Models.Services.Meetings.Internships.Modification.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.Shared.ApplicationRequestShared;

namespace services.Modules.services.Meetings.Internships.Modification.Queries.GetInternshipModificationSummary;

internal sealed class GetInternshipModificationSummaryHandler(
    IInternshipModificationRepository _internshipModificationRepository,
    IMapper mapper,
    IRequestActionLogRepository requestActionLogRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository
) : IRequestHandler<GetInternshipModificationSummaryQuery, InternshipModificationSummaryReadModel?>
{
    public async Task<InternshipModificationSummaryReadModel?> Handle(
        GetInternshipModificationSummaryQuery request,
        CancellationToken cancellationToken
    )
    {
        var result = await _internshipModificationRepository.GetInternshipModificationSummaryAsync(
            request.requestNumber,
            cancellationToken
        );

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            request.requestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        result.Modification.RequestActionLogs = mapper.Map<List<RequestActionLogModel>>(logs);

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

        result.Modification.EntityNameAr = entityName.NameAr;
        result.Modification.EntityNameEn = entityName.NameEn;

        return result;
    }
}
