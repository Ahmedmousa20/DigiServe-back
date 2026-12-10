using core.Extensions;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using FluentValidation;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.SaveDraft;

public class SaveAccompanyingCommercialDraftValidator : AbstractValidator<SaveAccompanyingCommercialAsDraftCommand>
{
    public SaveAccompanyingCommercialDraftValidator(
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
            .Must(x => x.JsonValue.CanDeserialize<CreateAccompanyingCommercialModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.NameAr
            )
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.NameAr
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.NameEn
            )
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("NameEn")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.NameEn
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.Description
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Description")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.Description
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.DescriptionAr
            )
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("DescriptionAr")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.DescriptionAr
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.Goals
            )
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Goals")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitClassificationAndTitle.Goals
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitAttendance.GroupName)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GroupName")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitAttendance.GroupName
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitAttendance.PaymentValue)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("PaymentValue")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitAttendance.PaymentValue
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.WorkplanDocId
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.BokkEventLocationDocId
            )
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.BokkEventLocationDocId
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.GeneralEventPlanDocId
            )
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("GeneralEventPlanDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.GeneralEventPlanDocId
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.Neighborhood)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Neighborhood")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.Neighborhood
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.Street)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("Street")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.Street
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.LocationDescription)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationDescription")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.LocationDescription
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.LocationLink)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("LocationLink")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.LocationLink
                )
            );

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.EventLayoutDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.EventLayoutDocId
                )
            );

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.MunicipalLicenseDocId
            )
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicense")
            .When(x =>
                !string.IsNullOrWhiteSpace(
                    x.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>().SummitPlace.MunicipalLicenseDocId
                )
            );
    }
}
