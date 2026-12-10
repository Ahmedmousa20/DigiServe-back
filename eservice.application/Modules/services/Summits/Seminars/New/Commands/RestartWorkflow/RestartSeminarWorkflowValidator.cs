using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Summits.Conferences.New.Commands.RestartWorkflow;
using services.Modules.services.Validations;

namespace services.Modules.services.Summits.Seminars.New.Commands.RestartWorkflow;

public sealed class RestartSeminarWorkflowValidator : AbstractValidator<RestartConferenceWorkflowCommand>
{
    public RestartSeminarWorkflowValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
