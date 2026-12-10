using AutoMapper;
using core.Entities.Services.VisaAttestationsRequests;
using Core.Models.Login;
using core.Models.Services.Cancellation.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.Services.VisaAttestation.ReadModels;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumberAndFKServiceId;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.VisaAttestation.Queries.GetByRequestNumber;

public class GetVisaAttestationDetailsByRequestNumberHandler(
    IGenericRepository<VisaAttestationRequest> visaAttestationRepository,
    IMediator mediator,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserProfileRepository userProfileRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetVisaAttestationDetailsByRequestNumberQuery, VisaAttestationDetailsModel>
{
    public async Task<VisaAttestationDetailsModel> Handle(
        GetVisaAttestationDetailsByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var visaAttestation = await visaAttestationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var parentInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == visaAttestation.ParentRequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == visaAttestation.RequestNumber,
            cancellationToken
        );

        var baseRequest = await mediator.Send(
            new GetByRequestNumberAndFKServiceIdQuery(visaAttestation.ParentRequestNumber!, request.FkServiceId),
            cancellationToken
        );

        var roleNames = userContext.RoleIds.Exist ? userContext.RoleIds.Value.ToList() : new List<string>();
        var isInternalUser = RoleNames.RoleRank.Select(x => x.Key).Intersect(roleNames).Any();
        int? modFkStatusId = inbox?.FKStatusId;
        string? modStatusNameAr = inbox?.StatusNameAr;
        string? modStatusNameEn = inbox?.StatusNameEn;

        if (inbox != null && modFkStatusId.HasValue)
        {
            var inboxStatus = (ApplicationRequestStatus)modFkStatusId.Value;

            var forceUnderProcessing =
                inboxStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                || inboxStatus == ApplicationRequestStatus.AwaitingLicenseEmployeeDecision
                || inboxStatus == ApplicationRequestStatus.PendingRequestSelection
                || inboxStatus == ApplicationRequestStatus.ReturnedForModification;

            if (!isInternalUser && forceUnderProcessing)
            {
                modFkStatusId = (int)ApplicationRequestStatus.UnderProcessing;
                modStatusNameAr = "قيد الدراسة";
                modStatusNameEn = "Under Processing";
            }
        }

        var result = new VisaAttestationDetailsModel(
            VisaAttestationReadModel: mapper.Map<VisaAttestationDetailsReadModel>(visaAttestation),
            ParentInbox: parentInbox,
            Inbox: inbox,
            BaseRequest: baseRequest
        );
        result.VisaAttestationReadModel.StatusAr = modStatusNameAr;
        result.VisaAttestationReadModel.StatusEn = modStatusNameEn;
        result.Inbox.ServiceNameAr = "تصديق على طلب تاشيرة";
        result.Inbox.ServiceNameEn = "Visa application approval";
        var creationUser = await userProfileRepository.GetUserProfileByIdAsync(
            visaAttestation.CreationUserId.Value,
            cancellationToken
        );

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            request.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );
        var mappedLogs = mapper.Map<List<RequestActionLogModel>>(logs);

        result.VisaAttestationReadModel.CreationUser = mapper.Map<UserProfileModel>(creationUser);
        result.VisaAttestationReadModel.RequestActionLogs = mappedLogs;

        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        result.Inbox.EntityAr = entityName.NameAr;
        result.Inbox.EntityEn = entityName.NameEn;
        return result;
    }
}
