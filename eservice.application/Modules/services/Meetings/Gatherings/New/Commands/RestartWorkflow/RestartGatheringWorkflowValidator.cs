using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Meetings.Gatherings.New.Commands.ReStartWorkflow;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.RestartWorkflow;

public sealed class RestartGatheringWorkflowValidator : AbstractValidator<RestartGatheringWorkflowCommand>
{
    public RestartGatheringWorkflowValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
