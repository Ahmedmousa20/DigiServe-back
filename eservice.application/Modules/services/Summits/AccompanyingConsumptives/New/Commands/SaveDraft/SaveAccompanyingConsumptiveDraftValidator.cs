using core.Extensions;
using core.Models.Services.Summit.AccompanyingConsumptives;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.SaveDraft;

public class SaveAccompanyingConsumptiveDraftValidator : AbstractValidator<SaveAccompanyingConsumptiveAsDraftCommand>
{
    public SaveAccompanyingConsumptiveDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<CreateAccompanyingConsumptiveModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.NameAr
            )
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.NameAr
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.NameEn
            )
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameEn")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.NameEn
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.Description
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Description")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.Description
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.DescriptionAr
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("DescriptionAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.DescriptionAr
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.Goals
            )
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Goals")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitClassificationAndTitle.Goals
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitAttendance.GroupName)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GroupName")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitAttendance.GroupName
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.WorkplanDocId
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.BokkEventLocationDocId
            )
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.BokkEventLocationDocId
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.GeneralEventPlanDocId
            )
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GeneralEventPlanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.GeneralEventPlanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.Neighborhood)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Neighborhood")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.Neighborhood
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.Street)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Street")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.Street
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.LocationDescription
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationDescription")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.LocationDescription
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.LocationLink)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationLink")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.LocationLink
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.EventLayoutDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.EventLayoutDocId
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.MunicipalLicenseDocId
            )
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicense")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>().SummitPlace.MunicipalLicenseDocId
                )
            );
    }
}
