using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetToComplete;

public sealed class GetGatheringModificationToCompleteDataValidator
    : AbstractValidator<GetGatheringModificationToCompleteDataQuery>
{
    public GetGatheringModificationToCompleteDataValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
