using core.Models.services;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetToComplete;

public sealed class GetLectureModificationToCompleteDataValidator
    : AbstractValidator<LectureModificationRequirementsCompletionModel>
{
    public GetLectureModificationToCompleteDataValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
