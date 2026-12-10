using core.Extensions;
using core.Models.services.Exhibition.Informatives;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.SaveDraft;

public class SaveInformativeAsDraftValidator : AbstractValidator<SaveInformativeAsDraftCommand>
{
    public SaveInformativeAsDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<InformativeModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.NameAr)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.NameAr)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.NameEn)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameEn")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.NameEn)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.Description)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Description")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.Description
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.DescriptionAr)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("DescriptionAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.DescriptionAr
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.Goals)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Goals")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<InformativeModel>().InformativeMainData.Goals)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeAttendance.GroupName)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GroupName")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativeAttendance.GroupName
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativeAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativeAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativeAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.WorkplanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.BokkEventLocationDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.ProductOwnershipDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("ProductOwnershipDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.ProductOwnershipDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.GeneralEventPlanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GeneralEventPlanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.GeneralEventPlanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.Region)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Region")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.Region)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.City)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("City")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.City)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.Neighborhood)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Neighborhood")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.Neighborhood
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.Street)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Street")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.Street)
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.LocationDescription)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationDescription")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.LocationDescription
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.LocationLink)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationLink")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.LocationLink
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.EventLayoutDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.EventLayoutDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.MunicipalLicenseDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicense")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<InformativeModel>().InformativePlace.MunicipalLicenseDocId
                )
            );
    }
}
