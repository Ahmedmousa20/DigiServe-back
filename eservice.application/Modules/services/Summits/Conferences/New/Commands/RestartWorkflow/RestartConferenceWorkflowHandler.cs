using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.Repository.Modules.Services.Summits.Conferences.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.Conferences.New.Commands.RestartWorkflow;

internal sealed record RestartConferenceWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IGatheringRepository gatheringRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    IConferenceRepository conferenceRepository
) : IRequestHandler<RestartConferenceWorkflowCommand>
{
    public async Task Handle(RestartConferenceWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var conference = await conferenceRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            conference.FKLinkedAccountId,
            cancellationToken
        );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == conference.CreationUserId,
            cancellationToken
        );

        var currentAssigneeUserId = inbox.FkCurrentAssigneeUserId;
        var statusId = await RestartWorkflowStatusResolver.ResolveStatusIdAsync(
            currentAssigneeUserId,
            userRepository,
            cancellationToken
        );
        var status = await statusRepository.GetByIdAsync(statusId, cancellationToken);

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                inbox.Id,
                conference.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                nameof(ServiceType.Conference),
                RequestProcessType.New
            ),
            cancellationToken
        );

        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        conference.ProcessInstanceId = instanceProcessId;
        applicationInboxRequestRepository.Update(inbox);
        conferenceRepository.Update(conference);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
    }
}
