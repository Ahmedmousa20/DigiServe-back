using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.New.Commands.RestartWorkflow;

internal sealed record RestartWorkshopWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    IWorkshopRepository workshopRepository
) : IRequestHandler<RestartWorkshopWorkflowCommand>
{
    public async Task Handle(RestartWorkshopWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var workshop = await workshopRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            workshop.FKLinkedAccountId,
            cancellationToken
        );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == workshop.CreationUserId,
            cancellationToken
        );

        var currentAssigneeUserId = inbox.FkCurrentAssigneeUserId;
        var statusId = await RestartWorkflowStatusResolver.ResolveStatusIdAsync(currentAssigneeUserId, userRepository, cancellationToken);
        var status = await statusRepository.GetByIdAsync(statusId, cancellationToken);

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                inbox.Id,
                workshop.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                nameof(ServiceType.Workshop),
                RequestProcessType.New
            ),
            cancellationToken
        );
        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
    }
}
