using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using integration.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.UpdateNewRequest;

internal sealed class UpdateNewApplicationInboxRequestHandler(
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IUserRepository userRepository,
    ISchedulerFactory schedulerFactory,
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IGenericRepository<ServicesCalenderLog> servicesCalenderLogRepository
) : IRequestHandler<UpdateNewApplicationInboxRequestCommand>
{
    public async Task Handle(UpdateNewApplicationInboxRequestCommand request, CancellationToken cancellationToken)
    {
        try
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
            if (
                (decision.HasValue && decision.Value != Decision.Pick && decision.Value != Decision.ReturnToApplicant)
                // picking keeps the request on the civil defense preview step, so keep the picker as the assignee
                || (statusEnum == ApplicationRequestStatus.AwaitingForPreviewCivilDefense && decision != Decision.Pick)
            )
                inbox.FkCurrentAssigneeUserId = null;

            await SaveStatusAndCalenderLogAsync(inbox, statusEnum, cancellationToken);
            #region cronjob
            if (request.Model.RequireLog)
                await ScheduleJobAsync(request.Model, statusEnum, previousStatus, decision, cancellationToken);
            #endregion
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "**************************************************************************************************************"
            );
            Console.WriteLine($"{ex.Message} |||   {ex.InnerException?.Message}");
            Console.WriteLine(
                "**************************************************************************************************************"
            );
        }
    }

    private async Task SaveStatusAndCalenderLogAsync(
        ApplicationInboxRequest inbox,
        ApplicationRequestStatus status,
        CancellationToken cancellationToken
    )
    {
        applicationInboxRequestRepository.Update(inbox);

        if (status != ApplicationRequestStatus.LicenseIssued)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        // Save the inbox first to serialize calendar logging for concurrent callbacks for this request.
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var docs = await servicesCalenderRepository
            .Query()
            .Where(doc => doc.FkRequestId == inbox.Id)
            .OrderByDescending(doc => doc.Id)
            .ToListAsync(cancellationToken);

        if (docs.Count > 0)
        {
            var latestLog = await servicesCalenderLogRepository
                .Query()
                .Where(log => log.FkRequestId == inbox.Id)
                .OrderByDescending(log => log.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestLog?.IsAddedToCalender != true)
            {
                await servicesCalenderLogRepository.AddAsync(
                    new ServicesCalenderLog
                    {
                        FkRequestId = inbox.Id,
                        RequestNumber = inbox.RequestNumber,
                        IsAddedToCalender = true,
                        CalenderDeclaration = docs.All(doc => doc.CalenderDeclaration),
                        CreationUserId = docs[0].CreationUserId ?? inbox.CreationUserId,
                    },
                    cancellationToken
                );
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);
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
            ProcessType = RequestProcessType.New,
            IsEventHeldOnSeparateDays = model.IsEventHeldOnSeparateDays,
        };
        switch (applicationRequestStatus)
        {
            case ApplicationRequestStatus.LicenseIssued:
                await ApplicationInboxRequestApprovedJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.RequestRejected:
                await ApplicationInboxRequestRejectedJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.AwaitingGeneralManagerDecision:
            case ApplicationRequestStatus.AwaitingLicensingManagerDecision:
            case ApplicationRequestStatus.AwaitingLicenseEmployeeDecision:
                // log picking
                if (decision.HasValue && decision == Decision.Pick)
                    await ApplicationInboxRequestPickedJob.StartTrigger(schedulerFactory, jobData);
                // log approval for employee & license manager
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
            case ApplicationRequestStatus.AwaitingForAttachCivilDefense:
                await ApplicationInboxRequestApprovedThenWaitingForAttachCivilDefenseJob.StartTrigger(
                    schedulerFactory,
                    jobData
                );
                break;
            case ApplicationRequestStatus.AwaitingForPreviewCivilDefense:
                // the status stays the same when the request is picked, so log the pick instead of an attachment
                if (decision.HasValue && decision == Decision.Pick)
                    await ApplicationInboxRequestPickedJob.StartTrigger(schedulerFactory, jobData);
                else
                    await ApplicationInboxRequestCivilDefenseAttachedJob.StartTrigger(schedulerFactory, jobData);
                break;
            case ApplicationRequestStatus.AwaitingForReAttachCivilDefense:
                await ApplicationInboxRequestCivilDefenseReAttachedJob.StartTrigger(schedulerFactory, jobData);
                break;
        }
    }
}
