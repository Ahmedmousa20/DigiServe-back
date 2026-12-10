using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.RestartWorkflow;

public sealed class RestartAccompanyingConsumptiveWorkflowValidator
    : AbstractValidator<RestartAccompanyingConsumptiveWorkflowCommand>
{
    public RestartAccompanyingConsumptiveWorkflowValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
