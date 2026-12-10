using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Commercials.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.RestartWorkflow;

internal sealed record RestartCommercialWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    ICommercialRepository commercialRepository,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<RestartCommercialWorkflowCommand>
{
    public async Task Handle(RestartCommercialWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var commercial = await commercialRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            commercial.FKLinkedAccountId,
            cancellationToken
        );
        var isNeedCivilDefenseBeforeLicenseIssued =
            commercial.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                commercial.FKLocationCategoryId.Value,
                cancellationToken
            );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == commercial.CreationUserId,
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
                commercial.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                nameof(ServiceType.Commercial),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            ),
            cancellationToken
        );
        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        commercial.ProcessInstanceId = instanceProcessId;
        applicationInboxRequestRepository.Update(inbox);
        commercialRepository.Update(commercial);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
    }
}
