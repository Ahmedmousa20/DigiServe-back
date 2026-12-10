using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetToComplete;

public sealed class GetLectureToCompleteDataValidator : AbstractValidator<GetLectureToCompleteDataQuery>
{
    public GetLectureToCompleteDataValidator(IApplicationInboxRequestRepository applicationInboxRequestRepository)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
