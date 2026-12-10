using infra.Repository.Modules.Services.ApplicationRequests;
using MediatR;
using services.Modules.services.Exhbition.Commercials.New.Commands.RestartWorkflow;
using services.Modules.services.Exhbition.Consumptives.New.Commands.RestartWorkflow;
using services.Modules.services.Exhbition.Informatives.New.Commands.RestartWorkflow;
using services.Modules.services.Meetings.Gatherings.New.Commands.ReStartWorkflow;
using services.Modules.services.Meetings.Internships.New.Commands.RestartWorkflow;
using services.Modules.services.Meetings.Lectures.New.Commands.RestartWorkflow;
using services.Modules.services.Meetings.Workshops.New.Commands.RestartWorkflow;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.RestartWorkflow;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.RestartWorkflow;
using services.Modules.services.Summits.Conferences.New.Commands.RestartWorkflow;
using services.Modules.services.Summits.Forums.New.Commands.RestartWorkflow;
using services.Modules.services.Summits.Seminars.New.Commands.RestartWorkflow;
using services.Modules.services.VisaAttestation.Command.RestartWorkflow;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.RestartWorkflow;

internal sealed class RestartApplicationInboxRequestWorkflowHandler(
    IMediator mediator,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<RestartApplicationInboxRequestWorkflowCommand>
{
    public async Task Handle(RestartApplicationInboxRequestWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.GetServiceIdByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        var serviceType = (ServiceType)inbox.FKServiceId;
        var processType = (ApplicationProcessType)inbox.ProcessId;

        var restartTask = processType switch
        {
            ApplicationProcessType.New => serviceType switch
            {
                ServiceType.Commercial => mediator.Send(new RestartCommercialWorkflowCommand(request.RequestNumber)),
                ServiceType.Consumptive => mediator.Send(new RestartConsumptiveWorkflowCommand(request.RequestNumber)),
                ServiceType.Informative => mediator.Send(new RestartInformativeWorkflowCommand(request.RequestNumber)),
                ServiceType.Gathering => mediator.Send(new RestartGatheringWorkflowCommand(request.RequestNumber)),
                ServiceType.Internship => mediator.Send(new RestartInternshipWorkflowCommand(request.RequestNumber)),
                ServiceType.Lecture => mediator.Send(new RestartLectureWorkflowCommand(request.RequestNumber)),
                ServiceType.Workshop => mediator.Send(new RestartWorkshopWorkflowCommand(request.RequestNumber)),
                ServiceType.AccompanyingCommercial => mediator.Send(
                    new RestartAccompanyingCommercialWorkflowCommand(request.RequestNumber)
                ),
                ServiceType.AccompanyingConsumptive => mediator.Send(
                    new RestartAccompanyingConsumptiveWorkflowCommand(request.RequestNumber)
                ),
                ServiceType.Conference => mediator.Send(new RestartConferenceWorkflowCommand(request.RequestNumber)),
                ServiceType.Forum => mediator.Send(new RestartForumWorkflowCommand(request.RequestNumber)),
                ServiceType.Seminar => mediator.Send(new RestartSeminarWorkflowCommand(request.RequestNumber)),
            },
            ApplicationProcessType.VisaAttestation => mediator.Send(
                new RestartVisaAttestationWorkflowCommand(request.RequestNumber)
            ),
        };

        await restartTask;
    }
}
