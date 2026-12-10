using core.Models.services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Internships.Modification.Queries.GetToComplete;

public sealed class GetInternshipModificationToCompleteDataValidator
    : AbstractValidator<InternshipModificationRequirementsCompletionModel>
{
    public GetInternshipModificationToCompleteDataValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
