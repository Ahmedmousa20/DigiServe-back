using core.Extensions;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.SaveDraft;

public class SaveCommercialDraftValidator : AbstractValidator<SaveCommercialAsDraftCommand>
{
    public SaveCommercialDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<CreateCommercialModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.NameAr)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.NameAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.NameEn)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameEn")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.NameEn
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.Description
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Description")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.Description
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.DescriptionAr
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("DescriptionAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.DescriptionAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.Goals)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Goals")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialClassificationAndTitle.Goals
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialAttendance.GroupName)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GroupName")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialAttendance.GroupName
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.WorkplanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.BokkEventLocationDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.GeneralEventPlanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GeneralEventPlanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.GeneralEventPlanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.Neighborhood)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Neighborhood")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.Neighborhood
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.Street)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Street")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.Street
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.LocationDescription)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationDescription")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.LocationDescription
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.LocationLink)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationLink")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.LocationLink
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.EventLayoutDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.EventLayoutDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.MunicipalLicenseDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicense")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateCommercialModel>().CommercialPlace.MunicipalLicenseDocId
                )
            );
    }
}
