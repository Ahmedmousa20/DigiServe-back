using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Meetings.Workshops.New.Queries.GetToComplete;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetToComplete;

public sealed class GetInternshipToCompleteDataValidator : AbstractValidator<GetWorkshopToCompleteDataQuery>
{
    public GetInternshipToCompleteDataValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
