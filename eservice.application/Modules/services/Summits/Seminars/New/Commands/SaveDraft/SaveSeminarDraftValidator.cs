using core.Extensions;
using core.Models.Services.Summit.Seminars;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.Seminars.New.Commands.SaveDraft;

public class SaveSeminarDraftValidator : AbstractValidator<SaveSeminarAsDraftCommand>
{
    public SaveSeminarDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<CreateSeminarModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.NameAr)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.NameAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.NameEn)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameEn")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.NameEn
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.Description)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Description")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.Description
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.DescriptionAr)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("DescriptionAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.DescriptionAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.Goals)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Goals")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitClassificationAndTitle.Goals
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitAttendance.GroupName)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GroupName")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitAttendance.GroupName
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.WorkplanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.BokkEventLocationDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.GeneralEventPlanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GeneralEventPlanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.GeneralEventPlanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.Neighborhood)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Neighborhood")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.Neighborhood)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.Street)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Street")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.Street)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.LocationDescription)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationDescription")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.LocationDescription
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.LocationLink)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationLink")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.LocationLink)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.EventLayoutDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.EventLayoutDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.MunicipalLicenseDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicense")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateSeminarModel>().SummitPlace.MunicipalLicenseDocId
                )
            );
    }
}
