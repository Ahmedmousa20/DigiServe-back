using AutoMapper;
using Core.Models.Login;
using core.Models.Services.Cancellation.ReadModels;
using core.Models.Services.RequestActionLogs;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Cancellation;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.UserContext;
using MediatR;
using Microsoft.EntityFrameworkCore;
using services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumberAndFKServiceId;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Queries.GetEmployeeCancelRequest;

public sealed record GetEmployeeCancellationRequestHandler(
    ICancellationRepository cancellationRepository,
    IMediator mediator,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IMapper mapper,
    IUserProfileRepository userProfileRepository,
    IUserContext userContext,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<GetEmployeeCancellationRequestQuery, EmployeeCancellationReadModel>
{
    public async Task<EmployeeCancellationReadModel> Handle(
        GetEmployeeCancellationRequestQuery request,
        CancellationToken cancellationToken
    )
    {
        var cancellationReadModel = await cancellationRepository.GetCancellationDetailsAsync(
            request.RequestNumber,
            cancellationToken
        );

        var parentInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == cancellationReadModel.ParentRequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == cancellationReadModel.RequestNumber,
            cancellationToken
        );

        var baseRequest = await mediator.Send(
            new GetByRequestNumberAndFKServiceIdQuery(cancellationReadModel.ParentRequestNumber!, request.ServiceId),
            cancellationToken
        );

        var logs = await requestActionLogRepository.GetLogsByRequestNumberAsync(
            request.RequestNumber,
            userContext.RoleNames.Value.Contains(RoleNames.Applicant),
            cancellationToken
        );

        //var projectedLogs = new List<RequestActionLog>();

        //foreach (var log in logs)
        //{
        //    var isFromUserDepartment =
        //        log.CreationUserRole == null
        //        || (userContext.RoleIds.Value != null && userContext.RoleIds.Value.Contains(log.CreationUserRole));

        //    if (isFromUserDepartment)
        //    {
        //        projectedLogs.Add(log);
        //    }
        //    else
        //    {
        //        projectedLogs.Add(
        //            new RequestActionLog
        //            {
        //                CreationDate = log.CreationDate,
        //                Status = new Status
        //                {
        //                    Id = 0,
        //                    Name = "Under Processing",
        //                    NameAr = "قيد الدراسة",
        //                    IsActive = true,
        //                },
        //                ActionType = new Core.Entities.Admin.Setting.EnumValue
        //                {
        //                    Id = 0,
        //                    Name = "Under Processing",
        //                    NameAr = "قيد الدراسة",
        //                    IsActive = true,
        //                },
        //                CreationUser = new Core.Models.Auth.ApplicationUser
        //                {
        //                    Profile = new Core.Entities.Auth.UserProfile { FullNameAr = "---", FullNameEn = "---" },
        //                },
        //            }
        //        );
        //    }
        //}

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
            || inboxStatus == ApplicationRequestStatus.ReturnedForModificationToManager
            || inboxStatus == ApplicationRequestStatus.ReturnedAfterModification
            || inboxStatus == ApplicationRequestStatus.ReturnedForModification;

            if (!isInternalUser && forceUnderProcessing)
            {
                modFkStatusId = (int)ApplicationRequestStatus.UnderProcessing;
                modStatusNameAr = "قيد الدراسة";
                modStatusNameEn = "Under Processing";
            }
        }
        var creationUser = await userProfileRepository.GetUserProfileByIdAsync(
            cancellationReadModel.CreationUserId.Value,
            cancellationToken
        );

        var mappedLogs = mapper.Map<List<RequestActionLogModel>>(logs);
        cancellationReadModel.RequestActionLogs = mappedLogs;
        cancellationReadModel.StatusAr = modStatusNameAr ?? cancellationReadModel.StatusAr;
        cancellationReadModel.Status = modStatusNameEn ?? cancellationReadModel.Status;
        // return combined parent model
        cancellationReadModel.CreationUser = mapper.Map<UserProfileModel>(creationUser);

        #region set entity name
        var entityName = await applicationRequestSharedService.GetEntityNameByTypeAsync(
            inbox.EntityTypeId,
            (int)inbox.FkLinkedAccountId,
            cancellationToken
        );

        cancellationReadModel.EntityNameAr = entityName.NameAr;
        cancellationReadModel.EntityName = entityName.NameEn;
        #endregion

        return new EmployeeCancellationReadModel(
            CancellationReadModel: cancellationReadModel,
            ParentInbox: parentInbox,
            Inbox: inbox,
            BaseRequest: baseRequest
        );
    }
}
