using core.Extensions;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.SaveDraft;

public class SaveConsumptiveDraftValidator : AbstractValidator<SaveConsumptiveAsDraftCommand>
{
    public SaveConsumptiveDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<CreateConsumptiveModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.NameAr)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.NameAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.NameEn)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameEn")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.NameEn
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.Description
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Description")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.Description
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.DescriptionAr
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("DescriptionAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.DescriptionAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.Goals)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Goals")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveClassificationAndTitle.Goals
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveAttendance.GroupName)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GroupName")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveAttendance.GroupName
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptiveAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.WorkplanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.BokkEventLocationDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.GeneralEventPlanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GeneralEventPlanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.GeneralEventPlanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.Neighborhood)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Neighborhood")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.Neighborhood
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.Street)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Street")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.Street
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.LocationDescription)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationDescription")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.LocationDescription
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.LocationLink)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationLink")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.LocationLink
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.EventLayoutDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.EventLayoutDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.MunicipalLicenseDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicense")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateConsumptiveModel>().ConsumptivePlace.MunicipalLicenseDocId
                )
            );
    }
}
