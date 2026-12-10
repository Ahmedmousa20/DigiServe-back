using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.RestartWorkflow;

internal sealed record RestartAccompanyingCommercialWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IGatheringRepository gatheringRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    IAccompanyingCommercialRepository accompanyingCommercialRepository
) : IRequestHandler<RestartAccompanyingCommercialWorkflowCommand>
{
    public async Task Handle(RestartAccompanyingCommercialWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var accompanyingCommercial = await accompanyingCommercialRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            accompanyingCommercial.FKLinkedAccountId,
            cancellationToken
        );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == accompanyingCommercial.CreationUserId,
            cancellationToken
        );

        var currentAssigneeUserId = inbox.FkCurrentAssigneeUserId;
        var statusId = await RestartWorkflowStatusResolver.ResolveStatusIdAsync(currentAssigneeUserId, userRepository, cancellationToken);
        var status = await statusRepository.GetByIdAsync(statusId, cancellationToken);

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                inbox.Id,
                accompanyingCommercial.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                nameof(ServiceType.AccompanyingCommercial),
                RequestProcessType.New
            ),
            cancellationToken
        );
        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        accompanyingCommercial.ProcessInstanceId = instanceProcessId;
        applicationInboxRequestRepository.Update(inbox);
        accompanyingCommercialRepository.Update(accompanyingCommercial);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
    }
}
