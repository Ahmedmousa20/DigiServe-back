using core.Models.services;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Workshops.Modification.Queries.GetToComplete;

public sealed class GetWorkshopModificationToCompleteDataValidator
    : AbstractValidator<WorkshopModificationRequirementsCompletionModel>
{
    public GetWorkshopModificationToCompleteDataValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
