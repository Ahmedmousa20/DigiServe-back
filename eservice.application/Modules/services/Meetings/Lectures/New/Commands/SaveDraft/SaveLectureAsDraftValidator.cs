using core.Extensions;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using services.Modules.services.Meetings.Validations.New.Draft;
using Services.Error;

namespace services.Modules.services.Meetings.Lectures.New.Commands.SaveDraft;

public sealed class SaveLectureAsDraftValidator : AbstractValidator<SaveLectureAsDraftCommand>
{
    public SaveLectureAsDraftValidator(
        IServiceRepository serviceRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IApplicantDraftRepository applicantDraftRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model)
            .NotNull()
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL)
            .NotEmpty()
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue)
            .NotNull()
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL)
            .NotEmpty()
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model)
            .Must(x => x.JsonValue.CanDeserialize<CreateLectureModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateLectureModel>().MeetingRequestCategoryAndAddressModel)
            .SetValidator(x => new MeetingRequestCategoryAndAddressDraftModelValidator());

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateLectureModel>().MeetingRequestDataModel)
            .SetValidator(x => new MeetingRequestDataDraftModelValidator());

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateLectureModel>().MeetingRequestOwnerDataModel)
            .SetValidator(x => new MeetingRequestOwnerDataDraftModelValidator());

        RuleFor(x => new DraftRequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new DraftRequestNumberValidator(applicantDraftRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
