using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Informatives.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.RestartWorkflow;

internal sealed record RestartInformativeWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    IInformativeRepository informativeRepository,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<RestartInformativeWorkflowCommand>
{
    public async Task Handle(RestartInformativeWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var informative = await informativeRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            informative.FKLinkedAccountId,
            cancellationToken
        );

        var isNeedCivilDefenseBeforeLicenseIssued =
            informative.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                informative.FKLocationCategoryId.Value,
                cancellationToken
            );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == informative.CreationUserId,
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
                informative.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                nameof(ServiceType.Informative),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            ),
            cancellationToken
        );
        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        informative.ProcessInstanceId = instanceProcessId;

        applicationInboxRequestRepository.Update(inbox);
        informativeRepository.Update(informative);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
        {
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
        }
    }
}
