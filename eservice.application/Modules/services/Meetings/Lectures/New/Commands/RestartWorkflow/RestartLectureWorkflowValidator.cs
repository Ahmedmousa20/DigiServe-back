using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Meetings.Internships.New.Commands.RestartWorkflow;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Lectures.New.Commands.RestartWorkflow;

public sealed class RestartLectureWorkflowValidator : AbstractValidator<RestartInternshipWorkflowCommand>
{
    public RestartLectureWorkflowValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
