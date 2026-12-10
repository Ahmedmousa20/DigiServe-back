using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using FluentValidation;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using Services.Error;
using services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Create;

public class CreateConsumptiveValidator : AbstractValidator<CreateConsumptiveCommand>
{
    public CreateConsumptiveValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IApplicantDraftRepository applicantDraftRepository,
        IGenericRepository<Hall> hallRepository,
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new GetActiveLinkedAccountQuery(userContext.LinkedAccountId.Value))
            .SetValidator(x => new GetActiveLinkedAccountValidator(linkedAccountRepository));

        RuleFor(x => x.Model).NotNull().WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle.FKServiceId)
            .NotNull()
            .NotEmpty()
            .WithName("FKServiceId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle)
            .NotNull()
            .WithName("ConsumptiveClassificationAndTitle")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.NameAr)
            .NotNull()
            .NotEmpty()
            .WithName("NameAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.ConsumptiveClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.ConsumptiveClassificationAndTitle.NameAr)
            );

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.NameEn)
            .NotNull()
            .NotEmpty()
            .WithName("NameEn")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.ConsumptiveClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.ConsumptiveClassificationAndTitle.NameEn)
            );

        // الوصف الترويجي إلزامي في قاعدة البيانات، فيُتحقق منه دائماً وليس فقط عند إرساله
        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.Description)
            .NotNull()
            .NotEmpty()
            .WithName("Description")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptiveClassificationAndTitle != null);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.DescriptionAr)
            .NotNull()
            .NotEmpty()
            .WithName("DescriptionAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptiveClassificationAndTitle != null);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.Goals)
            .NotNull()
            .NotEmpty()
            .WithName("Goals")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveClassificationAndTitle != null);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.Vision)
            .NotNull()
            .NotEmpty()
            .WithName("Vision")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage(4000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.ConsumptiveClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.ConsumptiveClassificationAndTitle.Vision)
            );

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.Message)
            .NotNull()
            .NotEmpty()
            .WithName("Message")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage(4000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.ConsumptiveClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.ConsumptiveClassificationAndTitle.Message)
            );

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.ShortName)
            .NotNull()
            .NotEmpty()
            .WithName("ShortName")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.ConsumptiveClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.ConsumptiveClassificationAndTitle.ShortName)
            );

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.Website)
            .NotNull()
            .NotEmpty()
            .WithName("Website")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptiveClassificationAndTitle != null);

        RuleFor(x => x.Model.ConsumptiveAttendance)
            .NotNull()
            .WithName("ConsumptiveAttendance")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => (int)x.Model.ConsumptiveAttendance!.AttendeesNumber)
            .NotNull()
            .NotEmpty()
            .WithName("AttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveAttendance?.AttendeesNumber is not null);

        RuleFor(x => x.Model.ConsumptiveParticipantsData!.ConsumptiveTargetEntities)
            .NotNull()
            .NotEmpty()
            .WithName("ConsumptiveTargetEntities")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveParticipantsData != null
                && x.Model.ConsumptiveParticipantsData.OtherTargetEntity == null
            );

        RuleFor(x => x.Model.ConsumptiveAttendance!.GroupName)
            .NotNull()
            .NotEmpty()
            .WithName("GroupName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveAttendance != null
                && (
                    x.Model.ConsumptiveParticipantsData.ConsumptiveTargetEntities == null
                    || !x.Model.ConsumptiveParticipantsData.ConsumptiveTargetEntities.Any()
                )
            );

        RuleFor(x => x.Model.ConsumptiveAttendance!.ConsumptiveTargetGroups)
            .NotNull()
            .NotEmpty()
            .WithName("ConsumptiveTargetGroups")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveAttendance != null && x.Model.ConsumptiveAttendance.GroupName == null);

        RuleFor(x => x.Model.ConsumptiveDate)
            .NotNull()
            .WithName("ConsumptiveDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveDate!.IssueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("IssueDateGregorian")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveDate.IsEventHeldOnSeparateDays == false);

        RuleFor(x => x.Model.ConsumptiveDate!.DueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("DueDateGregorian")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveDate.IsEventHeldOnSeparateDays == false);

        RuleFor(x => x.Model.ConsumptiveDate!.DueDateGregorian.Value.Date)
            .GreaterThanOrEqualTo(x => x.Model.ConsumptiveDate!.IssueDateGregorian.Value.Date)
            .WithMessage(ErrorMessages.DUE_DATE_MUST_BE_GREATER_THAN_ISSUE_DATE)
            .When(x =>
                x.Model.ConsumptiveDate?.IssueDateGregorian != null && x.Model.ConsumptiveDate?.DueDateGregorian != null
            )
            .When(x => x.Model.ConsumptiveDate.IsEventHeldOnSeparateDays == false);

        RuleFor(x => x.Model.ConsumptiveDate!.ConsumptiveDates)
            .NotNull()
            .NotEmpty()
            .WithName("ConsumptiveDates")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveDate.IsEventHeldOnSeparateDays == true);

        RuleFor(x => x.Model.ConsumptiveDate!.TimeFrom)
            .NotNull()
            .NotEmpty()
            .WithName("TimeFrom")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveDate!.TimeTo)
            .NotNull()
            .NotEmpty()
            .WithName("TimeTo")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff)
            .NotNull()
            .WithName("ConsumptiveOwnerAndStaff")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.FKEventManagerId)
            .NotNull()
            .NotEmpty()
            .WithName("FKEventManagerId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.NumberOfTemporaryJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfTemporaryJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.NumberOfPermanentJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfPermanentJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.AuthorizationLetterAttachmentDocId)
            .NotNull()
            .NotEmpty()
            .WithName("AuthorizationLetterAttachmentDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveOwnerAndStaff != null
                && (bool)x.Model.ConsumptiveOwnerAndStaff.IsEventOwnerGovernmentOrOther
            );

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.OwnerEntityName)
            .NotNull()
            .NotEmpty()
            .WithName("OwnerEntityName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveOwnerAndStaff != null && (bool)!x.Model.ConsumptiveOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.BusinessActivity)
            .NotNull()
            .NotEmpty()
            .WithName("BusinessActivity")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveOwnerAndStaff != null && (bool)!x.Model.ConsumptiveOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.ResponsiblePersonName)
            .NotNull()
            .NotEmpty()
            .WithName("ResponsiblePersonName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveOwnerAndStaff != null && (bool)!x.Model.ConsumptiveOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.MobileNumber)
            .NotNull()
            .NotEmpty()
            .WithName("MobileNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveOwnerAndStaff != null && (bool)!x.Model.ConsumptiveOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.ConsumptiveOwnerAndStaff!.Email)
            .NotNull()
            .NotEmpty()
            .WithName("Email")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveOwnerAndStaff != null && (bool)!x.Model.ConsumptiveOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.ConsumptivePlace)
            .NotNull()
            .WithName("ConsumptivePlace")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptivePlace!.FKLocationCategoryId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationCategoryId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptivePlace!.FKRegionId)
            .NotNull()
            .NotEmpty()
            .WithName("FKRegionId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.FKCityId)
            .NotNull()
            .NotEmpty()
            .WithName("FKCityId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.Neighborhood)
            .NotNull()
            .NotEmpty()
            .WithName("Neighborhood")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)!x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.Street)
            .NotNull()
            .NotEmpty()
            .WithName("Street")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)!x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.LocationDescription)
            .NotNull()
            .NotEmpty()
            .WithName("LocationDescription")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)!x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.LocationLink)
            .NotNull()
            .NotEmpty()
            .WithName("LocationLink")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)!x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.FKLocationId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.NumberRegions)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.AmountOfRentedSpace)
            .NotNull()
            .NotEmpty()
            .WithName("AmountOfRentedSpace")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                x.Model.ConsumptivePlace != null && !string.IsNullOrWhiteSpace(x.Model.ConsumptivePlace.WorkplanDocId)
            );

        RuleFor(x => x.Model.ConsumptivePlace!.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                x.Model.ConsumptivePlace != null
                && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant
                && !string.IsNullOrWhiteSpace(x.Model.ConsumptivePlace.BokkEventLocationDocId)
            );

        RuleFor(x => x.Model.ConsumptivePlace!.GeneralEventPlanDocId)
            .NotNull()
            .NotEmpty()
            .WithName("GeneralEventPlanDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.EventLayoutDocId)
            .NotNull()
            .NotEmpty()
            .WithName("EventLayoutDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)!x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.MunicipalLicenseDocId)
            .NotNull()
            .NotEmpty()
            .WithName("MunicipalLicenseDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.ConsumptivePlace != null && (bool)!x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptivePlace!.Halls)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptivePlace != null && (bool)x.Model.ConsumptivePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConsumptiveParticipantsData)
            .NotNull()
            .WithName("ConsumptiveParticipantsData")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConsumptiveClassificationAndTitle!.EventLocalOccurrencesPerYear)
            .NotNull()
            .NotEmpty()
            .WithName("EventLocalOccurrencesPerYear")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConsumptiveClassificationAndTitle != null
                && x.Model.ConsumptiveClassificationAndTitle!.IsRepeated == true
            );

        RuleFor(x => x.Model.ConsumptiveParticipantsData!.InternationalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("InternationalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveParticipantsData != null);

        RuleFor(x => x.Model.ConsumptiveParticipantsData!.LocalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("LocalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveParticipantsData != null);

        //RuleFor(x => x.Model.ConsumptiveParticipantsData!.SpeakersCount)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("SpeakersCount")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .When(x => x.Model.ConsumptiveParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        //RuleFor(x => x.Model.ConsumptiveParticipantsData!.ExhibitionAssociatedLecturesAndWorkshops)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("ExhibitionAssociatedLecturesAndWorkshops")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .When(x => x.Model.ConsumptiveParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        RuleFor(x => x.Model.ConsumptiveParticipantsData!.ConsumptiveSideEvent)
            .NotNull()
            .NotEmpty()
            .WithName("ConsumptiveSideEvent")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveParticipantsData?.HasAccompanyingEvents == true);

        RuleFor(x => x.Model.ConsumptiveParticipantsData!.ConsumptiveSponsors)
            .NotNull()
            .NotEmpty()
            .WithName("ConsumptiveSponsors")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConsumptiveParticipantsData?.HasEventSponsors == true);

        //RuleFor(x => x.Model.ConsumptiveParticipantsData!.ConsumptiveProduct)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("ConsumptiveProduct")
        //    .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ServiceAttachmentModel)
            .NotNull()
            .WithName("ServiceAttachmentModel")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.TermsAndConditionsAgreement)
            .NotNull()
            .WithName("TermsAndConditionsAgreement")
            .WithMessage(ErrorMessages.RequiredInput);

        #region Business validations
        RuleFor(x => x)
            .MustAsync(
                async (request, cancellationToken) =>
                {
                    if (request.Model?.ConsumptivePlace?.IsLocationCategoryPermenant != true)
                        return true;

                    var hallIds = request.Model.ConsumptivePlace?.Halls?.Select(h => h.FKHallId).Distinct().ToList();
                    if (hallIds == null || hallIds.Count == 0)
                        return true;

                    var halls = await hallRepository.GetWithIncludesAndConditionAsync(h => hallIds.Contains(h.Id));
                    var totalCapacity = halls.Sum(h => h.Capacity);

                    var totalVisitors = request.Model.ConsumptiveAttendance?.AttendeesNumber ?? 0;

                    return totalCapacity >= totalVisitors;
                }
            )
            .WithMessage(
                ErrorMessages.TOTAL_HALL_CAPACITY_MUST_BE_GREATER_THAN_OR_EQUAL_LOCAL_AND_INTERNATIONAL_VISITORS
            )
            .When(x => x.Model?.ConsumptivePlace?.IsLocationCategoryPermenant == true);
        #endregion
    }
}
