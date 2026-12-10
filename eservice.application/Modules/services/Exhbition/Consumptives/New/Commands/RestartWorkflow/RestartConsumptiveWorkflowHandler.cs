using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Consumptives.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.RestartWorkflow;

internal sealed record RestartConsumptiveWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    IConsumptiveRepository consumptiveRepository,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<RestartConsumptiveWorkflowCommand>
{
    public async Task Handle(RestartConsumptiveWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var consumptive = await consumptiveRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            consumptive.FKLinkedAccountId,
            cancellationToken
        );

        var isNeedCivilDefenseBeforeLicenseIssued =
            consumptive.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                consumptive.FKLocationCategoryId.Value,
                cancellationToken
            );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == consumptive.CreationUserId,
            cancellationToken
        );

        var currentAssigneeUserId = inbox.FkCurrentAssigneeUserId;
        var preserveCivilDefenseStatus =
            inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingForAttachCivilDefense
            || inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingForPreviewCivilDefense
            || inbox.FKStatusId == (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense;
        var statusId = preserveCivilDefenseStatus
            ? inbox.FKStatusId
            : await RestartWorkflowStatusResolver.ResolveStatusIdAsync(
                currentAssigneeUserId,
                userRepository,
                cancellationToken
            );
        var status = await statusRepository.GetByIdAsync(statusId, cancellationToken);

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                inbox.Id,
                consumptive.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                nameof(ServiceType.Consumptive),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            ),
            cancellationToken
        );
        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        consumptive.ProcessInstanceId = instanceProcessId;
        applicationInboxRequestRepository.Update(inbox);
        consumptiveRepository.Update(consumptive);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
    }
}
