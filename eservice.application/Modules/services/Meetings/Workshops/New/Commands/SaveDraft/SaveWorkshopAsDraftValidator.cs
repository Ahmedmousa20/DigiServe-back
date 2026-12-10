using core.Extensions;
using core.Models.Services;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Meetings.Validations.New.Draft;

namespace services.Modules.services.Meetings.Workshops.New.Commands.SaveDraft;

public sealed class SaveWorkshopAsDraftValidator : AbstractValidator<SaveWorkshopAsDraftCommand>
{
    public SaveWorkshopAsDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<CreateWorkshopModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateWorkshopModel>().MeetingRequestCategoryAndAddressModel)
            .SetValidator(x => new MeetingRequestCategoryAndAddressDraftModelValidator());

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateWorkshopModel>().MeetingRequestDataModel)
            .SetValidator(x => new MeetingRequestDataDraftModelValidator());

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateWorkshopModel>().MeetingRequestOwnerDataModel)
            .SetValidator(x => new MeetingRequestOwnerDataDraftModelValidator());

        RuleFor(x => new DraftRequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new DraftRequestNumberValidator(applicantDraftRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
