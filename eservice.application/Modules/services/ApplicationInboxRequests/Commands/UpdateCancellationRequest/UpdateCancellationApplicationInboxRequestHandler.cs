using core.Entities.services;
using core.Extensions;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using integration.Models;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.CronJobs.ApplicationInboxRequests.Jobs.Cancellation;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.UpdateCancellationRequest;

internal sealed class UpdateCancellationApplicationInboxRequestHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IUserRepository userRepository,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<UpdateCancellationApplicationInboxRequestCommand>
{
    public async Task Handle(
        UpdateCancellationApplicationInboxRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var statusEnum = request.Model.Status.ConvertApplicationRequestStatusEnumValue();
        var previousStatus = (ApplicationRequestStatus)inbox.FKStatusId;
        var statusId = (int)statusEnum;
        if (
            (ApplicationRequestStatus)inbox.FKStatusId == ApplicationRequestStatus.PendingInvoicePayment
            && inbox.FKStatusId == statusId
        )
            return;
        Decision? decision = null;
        if (request.Model.Decision != null)
        {
            decision = request.Model.Decision.ConvertDecisionEnumValue();
            if (decision == Decision.Pick)
            {
                inbox.FkCurrentAssigneeUserId = request.Model.LastAssigneeUserId;
                inbox = await HandlePickingApplicationInboxStatusAsync(
                    request.Model.RequestNumber,
                    request.Model.LastAssigneeUserId,
                    inbox
                );
            }
        }
        var status = await statusRepository.FindByConditionAsync(x => x.Id == statusId, cancellationToken);
        inbox.FKStatusId = statusId;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;

        if (decision.HasValue && decision.Value != Decision.Pick && decision.Value != Decision.ReturnToApplicant)
            inbox.FkCurrentAssigneeUserId = null;

        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region cron job
        if (request.Model.RequireLog)
            await ScheduleJobAsync(request.Model, statusEnum, previousStatus, decision, cancellationToken);
        #endregion
    }

    async Task<ApplicationInboxRequest> HandlePickingApplicationInboxStatusAsync(
        string requestNumber,
        string userId,
        ApplicationInboxRequest inbox,
        CancellationToken cancellationToken = default
    )
    {
        var userWithRoles = await userRepository.GetUserWithRolesByIdAsync(userId, cancellationToken);
        var userRoleNmas = userWithRoles.Roles.Select(x => x.RoleName);

        if (userRoleNmas.Contains(RoleNames.GenManLicName))
        {
            inbox.GeneralManagerUserId = userId;
            inbox.GeneralManagerNameAr = userWithRoles.User.Profile.FullNameAr;
            inbox.GeneralManagerNameEn = userWithRoles.User.Profile.FullNameEn;
            return inbox;
        }

        if (userRoleNmas.Contains(RoleNames.ManLicName))
        {
            inbox.ManagerLicenceUserId = userId;
            inbox.ManagerLicenceNameAr = userWithRoles.User.Profile.FullNameAr;
            inbox.ManagerLicenceNameEn = userWithRoles.User.Profile.FullNameEn;
            return inbox;
        }

        if (userRoleNmas.Contains(RoleNames.EmpLicName))
        {
            inbox.EmployeeUserId = userId;
            inbox.EmployeeNameAr = userWithRoles.User.Profile.FullNameAr;
            inbox.EmployeeNameEn = userWithRoles.User.Profile.FullNameEn;
            return inbox;
        }
        return inbox;
    }

    async Task ScheduleJobAsync(
        FlowableCallbackModel model,
        ApplicationRequestStatus applicationRequestStatus,
        ApplicationRequestStatus previousStatus,
        Decision? decision,
        CancellationToken cancellationToken = default
    )
    {
        ApplicationInboxRequestJobData jobData = new()
        {
            RequestNumber = model.RequestNumber,
            Decision = decision,
            ActorUserId = string.IsNullOrWhiteSpace(model.CurrentAssigneeUserId)
                ? model.LastAssigneeUserId
                : model.CurrentAssigneeUserId,
            Role = string.IsNullOrWhiteSpace(model.CurrentAssigneeRole)
                ? model.lastAssigneeRole
                : model.CurrentAssigneeRole,
            ServiceType = model.ServiceType.ConvertToServiceTypeEnumValue(),
            ApplicantUserId = model.ApplicantUserId,
            ExternalMessage = model.ExternalMessage.FromBase64Utf8(),
            InternalMessage = model.InternalMessage.FromBase64Utf8(),
            ProcessType = RequestProcessType.CancellationRequest,
            IsEventHeldOnSeparateDays = model.IsEventHeldOnSeparateDays,
        };
        switch (applicationRequestStatus)
        {
            case ApplicationRequestStatus.CanceledRequest:
            case ApplicationRequestStatus.LicenseIssued:
                await CancellationRequestApprovedJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.RequestRejected:
                await ApplicationInboxRequestRejectedJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.AwaitingGeneralManagerDecision:
            case ApplicationRequestStatus.AwaitingLicensingManagerDecision:
            case ApplicationRequestStatus.AwaitingLicenseEmployeeDecision:
                if (decision.HasValue && decision == Decision.Pick)
                    await ApplicationInboxRequestPickedJob.StartTrigger(schedulerFactory, jobData);
                else if (
                    (
                        applicationRequestStatus == ApplicationRequestStatus.AwaitingGeneralManagerDecision
                        || applicationRequestStatus == ApplicationRequestStatus.AwaitingLicensingManagerDecision
                    )
                    && decision.HasValue
                    && decision != Decision.Pick
                    && previousStatus != ApplicationRequestStatus.ReturnedForModification
                    && previousStatus != ApplicationRequestStatus.ReturnedForModificationToManager
                )
                {
                    await ApplicationInboxRequestBasicApprovedJob.StartTrigger(schedulerFactory, jobData);
                }
                break;

            case ApplicationRequestStatus.AwaitingForApplicantEditAfterReturn:
                await ApplicationInboxRequestReturnedToApplicantJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.PendingCompletionOfRequirements:
                await ApplicationInboxRequestReturnedToApplicantJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.PendingInvoicePayment:
                await ApplicationInboxRequestPendingForInvoicePaymentJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.ReturnedForModification:
            case ApplicationRequestStatus.ReturnedForModificationToManager:
                await ApplicationInboxRequestReturnedForModificationJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.ReturnedAfterModification:
                await ApplicationInboxRequestReturnedAfterModificationJob.StartTrigger(schedulerFactory, jobData);
                break;
        }
    }
}
