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

namespace services.Modules.services.Summits.Conferences.New.Commands.Create;

public class CreateConferenceValidator : AbstractValidator<CreateConferenceCommand>
{
    public CreateConferenceValidator(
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

        RuleFor(x => x.Model.SummitClassificationAndTitle.FKServiceId)
            .NotNull()
            .NotEmpty()
            .WithName("FKServiceId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle.FKEconomicSectionId)
            .NotNull()
            .NotEmpty()
            .WithName("FKEconomicSectionId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle.FKClassificationGroupId)
            .NotNull()
            .NotEmpty()
            .WithName("FKClassificationGroupId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle.FKCategoryId)
            .NotNull()
            .NotEmpty()
            .WithName("FKCategoryId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle)
            .NotNull()
            .WithName("ConferenceClassificationAndTitle")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle!.NameAr)
            .NotNull()
            .NotEmpty()
            .WithName("NameAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.NameAr)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.NameEn)
            .NotNull()
            .NotEmpty()
            .WithName("NameEn")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.NameEn)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.Description)
            .NotNull()
            .NotEmpty()
            .WithName("Description")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.Description)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.DescriptionAr)
            .NotNull()
            .NotEmpty()
            .WithName("DescriptionAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.DescriptionAr)
            );
        RuleFor(x => x.Model.SummitClassificationAndTitle!.TopicDescription)
            .NotNull()
            .NotEmpty()
            .WithName("TopicDescription")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.TopicDescription)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.Goals)
            .NotNull()
            .NotEmpty()
            .WithName("Goals")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitClassificationAndTitle != null);

        RuleFor(x => x.Model.SummitClassificationAndTitle!.Vision)
            .NotNull()
            .NotEmpty()
            .WithName("Vision")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage(4000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.Vision)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.Message)
            .NotNull()
            .NotEmpty()
            .WithName("Message")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage(4000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.Message)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.ShortName)
            .NotNull()
            .NotEmpty()
            .WithName("ShortName")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.ShortName)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle.SummitMediaCoverageLevels)
            .Must(l => l != null && l.Any())
            .WithName("FkMediaCoverageLevel")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle!.Website)
            .NotNull()
            .NotEmpty()
            .WithName("Website")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitClassificationAndTitle != null);

        RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("ConferenceInternationalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation == null
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("ConferenceLocalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation == null
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("ConferenceLocalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation == null
            );

        When(
            x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.EventLocalOccurrencesPerYear > 1,
            () =>
            {
                RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation)
                    .Must(list => list != null && list.Any())
                    .WithName("ConferenceLocalPreviousEventLocation")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleForEach(x => x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation)
                    .ChildRules(item =>
                    {
                        item.RuleFor(i => i.FkCityId).GreaterThan(0).WithMessage("City is required.");

                        item.RuleFor(i => i.LocalVersionNumber)
                            .NotEmpty()
                            .WithMessage("Local Version Number is required.");

                        item.RuleFor(i => i.LocalEventDateGregorian)
                            .NotEmpty()
                            .WithMessage("Gregorian Event Date is required.");

                        item.RuleFor(i => i.LocalEventDateHijri)
                            .NotEmpty()
                            .WithMessage("Hijri Event Date is required.");
                    });
            }
        );

        When(
            x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.EventUInternationalOccurrencesPerYear > 1,
            () =>
            {
                RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation)
                    .Must(list => list != null && list.Any())
                    .WithName("ConferenceInternationalPreviousEventLocation")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleForEach(x => x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation)
                    .ChildRules(item =>
                    {
                        item.RuleFor(i => i.FkCountryId).GreaterThan(0).WithMessage("Country is required.");

                        item.RuleFor(i => i.InternationalVersionNumber)
                            .NotEmpty()
                            .WithMessage("International Version Number is required.");

                        item.RuleFor(i => i.InternationalEventDateGregorian)
                            .NotEmpty()
                            .WithMessage("Gregorian Event Date is required.");

                        item.RuleFor(i => i.InternationalEventDateHijri)
                            .NotEmpty()
                            .WithMessage("Hijri Event Date is required.");
                    });
            }
        );

        RuleFor(x => x.Model.SummitAttendance)
            .NotNull()
            .WithName("SummitAttendance")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => (int)x.Model.SummitAttendance!.LocalAttendeesNumber)
            .NotNull()
            .NotEmpty()
            .WithName("LocalAttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitAttendance?.LocalAttendeesNumber is not null);

        RuleFor(x => (int)x.Model.SummitAttendance!.InternationalAttendeesNumber)
            .NotNull()
            .GreaterThanOrEqualTo(0)
            .WithName("InternationalAttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitAttendance?.InternationalAttendeesNumber is not null);

        RuleFor(x => x.Model.SummitAttendance!.HasFees)
            .NotNull()
            .NotEmpty()
            .WithName("GroupName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitAttendance != null
                && (
                    x.Model.ConferenceParticipantsData.SummitTargetEntities == null
                    || !x.Model.ConferenceParticipantsData.SummitTargetEntities.Any()
                )
            );

        RuleFor(x => x.Model.SummitAttendance!.SummitTargetGroups)
            .NotNull()
            .NotEmpty()
            .WithName("PaymentValue")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitAttendance!.HasFees == true);

        RuleFor(x => x.Model.SummitAttendance!.PaymentValue)
            .NotEmpty()
            .WithName("PaymentValue")
            .WithMessage("Payment value is required when the summit has fees.")
            .When(x => x.Model.SummitAttendance!.HasFees == true);

        RuleFor(x => x.Model.SummitDate).NotNull().WithName("SummitDate").WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitDate!.IssueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("IssueDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitDate!.DueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("DueDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitDate!.DueDateGregorian.Value.Date)
            .GreaterThanOrEqualTo(x => x.Model.SummitDate!.IssueDateGregorian.Value.Date)
            .WithMessage(ErrorMessages.DUE_DATE_MUST_BE_GREATER_THAN_ISSUE_DATE)
            .When(x => x.Model.SummitDate?.IssueDateGregorian != null && x.Model.SummitDate?.DueDateGregorian != null);

        RuleFor(x => x.Model.SummitDate!.TimeFrom)
            .NotNull()
            .NotEmpty()
            .WithName("TimeFrom")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitDate!.TimeTo)
            .NotNull()
            .NotEmpty()
            .WithName("TimeTo")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff)
            .NotNull()
            .WithName("SummitOwnerAndStaff")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.IsEventOwnerGovernmentOrOther)
            .NotNull()
            .NotEmpty()
            .WithName("IsEventOwnerGovernmentOrOther")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.IsInsideKingdom)
            .NotNull()
            .When(x => x.Model.SummitOwnerAndStaff!.IsEventOwnerGovernmentOrOther == true)
            .WithName("IsInsideKingdom")
            .WithMessage(ErrorMessages.RequiredInput);

        When(
            x =>
                x.Model.SummitOwnerAndStaff?.IsEventOwnerGovernmentOrOther == true
                && x.Model.SummitOwnerAndStaff?.IsInsideKingdom == true,
            () =>
            {
                RuleFor(x => x.Model.SummitOwnerAndStaff!.UnifiedNumber)
                    .NotNull()
                    .NotEmpty()
                    .WithName("UnifiedNumber")
                    .WithMessage(ErrorMessages.RequiredInput)
                    .Must(n => string.IsNullOrEmpty(n) || n.StartsWith("7"))
                    .WithMessage("Unified Number must start with 7.");
            }
        );

        RuleFor(x => x.Model.SummitOwnerAndStaff!.AuthorizationLetterAttachmentDocId)
            .NotNull()
            .When(x => x.Model.SummitOwnerAndStaff!.IsEventOwnerGovernmentOrOther == true)
            .WithName("AuthorizationLetterAttachmentDocId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.OwnerEntityName)
            .NotNull()
            .NotEmpty()
            .When(x =>
                x.Model.SummitOwnerAndStaff!.IsInsideKingdom == false
                && x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther == true
            )
            .WithName("OwnerEntityName")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.BusinessActivity)
            .NotNull()
            .NotEmpty()
            .When(x =>
                x.Model.SummitOwnerAndStaff!.IsInsideKingdom == false
                && x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther == true
            )
            .WithName("BusinessActivity")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.ResponsiblePersonName)
            .NotNull()
            .NotEmpty()
            .When(x =>
                x.Model.SummitOwnerAndStaff!.IsInsideKingdom == false
                && x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther == true
            )
            .WithName("ResponsiblePersonName")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.MobileNumber)
            .NotNull()
            .NotEmpty()
            .When(x =>
                x.Model.SummitOwnerAndStaff!.IsInsideKingdom == false
                && x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther == true
            )
            .WithName("SummitOwnerAndStaff.MobileNumber")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.Email)
            .NotNull()
            .NotEmpty()
            .When(x =>
                x.Model.SummitOwnerAndStaff!.IsInsideKingdom == false
                && x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther == true
            )
            .WithName("OwningEntityEmail")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.NumberOfTemporaryJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfTemporaryJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.NumberOfPermanentJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfPermanentJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.FKEventManagerId)
            .NotNull()
            .NotEmpty()
            .WithName("FKEventManagerId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitOwnerAndStaff!.AuthorizationLetterAttachmentDocId)
            .NotNull()
            .When(x => x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther == true)
            .WithName("AuthorizationLetterAttachmentDocId")
            .WithMessage(ErrorMessages.RequiredInput);

        When(
            x => x.Model.SummitOwnerAndStaff?.IsInsideKingdom == false,
            () =>
            {
                RuleFor(x => x.Model.SummitOwnerAndStaff!.OwnerEntityName)
                    .NotEmpty()
                    .WithName("OwnerEntityName")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleFor(x => x.Model.SummitOwnerAndStaff!.BusinessActivity)
                    .NotEmpty()
                    .WithName("BusinessActivity")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleFor(x => x.Model.SummitOwnerAndStaff!.ResponsiblePersonName)
                    .NotEmpty()
                    .WithName("ResponsiblePersonName")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleFor(x => x.Model.SummitOwnerAndStaff!.MobileNumber)
                    .NotEmpty()
                    .WithName("MobileNumber")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleFor(x => x.Model.SummitOwnerAndStaff!.Email)
                    .NotEmpty()
                    .WithName("Email")
                    .WithMessage(ErrorMessages.RequiredInput);
            }
        );

        RuleFor(x => x.Model.SummitPlace).NotNull().WithName("SummitPlace").WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitPlace!.FKLocationCategoryId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationCategoryId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitPlace!.FKRegionId)
            .NotNull()
            .NotEmpty()
            .WithName("FKRegionId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.FKCityId)
            .NotNull()
            .NotEmpty()
            .WithName("FKCityId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.Neighborhood)
            .NotNull()
            .NotEmpty()
            .WithName("Neighborhood")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)!x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.Street)
            .NotNull()
            .NotEmpty()
            .WithName("Street")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)!x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.LocationDescription)
            .NotNull()
            .NotEmpty()
            .WithName("LocationDescription")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)!x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.LocationLink)
            .NotNull()
            .NotEmpty()
            .WithName("LocationLink")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)!x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.FKLocationId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.NumberRegions)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.AmountOfRentedSpace)
            .NotNull()
            .NotEmpty()
            .WithName("AmountOfRentedSpace")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x => x.Model.SummitPlace != null && !string.IsNullOrWhiteSpace(x.Model.SummitPlace.WorkplanDocId));

        RuleFor(x => x.Model.SummitPlace!.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                x.Model.SummitPlace != null
                && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant
                && !string.IsNullOrWhiteSpace(x.Model.SummitPlace.BokkEventLocationDocId)
            );

        RuleFor(x => x.Model.SummitPlace!.GeneralEventPlanDocId)
            .NotNull()
            .NotEmpty()
            .WithName("GeneralEventPlanDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.EventLayoutDocId)
            .NotNull()
            .NotEmpty()
            .WithName("EventLayoutDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)!x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.MunicipalLicenseDocId)
            .NotNull()
            .NotEmpty()
            .WithName("MunicipalLicenseDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.SummitPlace != null && (bool)!x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.SummitPlace!.Halls)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitPlace != null && (bool)x.Model.SummitPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.ConferenceParticipantsData)
            .NotNull()
            .WithName("ConferenceParticipantsData")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.ConferenceParticipantsData!.InternationalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("InternationalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConferenceParticipantsData != null
                && x.Model.ConferenceParticipantsData.HasAccompanyingExhibition == true
            );

        RuleFor(x => x.Model.ConferenceParticipantsData!.LocalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("LocalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConferenceParticipantsData != null
                && x.Model.ConferenceParticipantsData.HasAccompanyingExhibition == true
            );

        RuleFor(x => x.Model.ConferenceParticipantsData!.AmountOfRentedSpaceForParticipants)
            .NotNull()
            .NotEmpty()
            .WithName("AmountOfRentedSpaceForParticipants")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConferenceParticipantsData != null
                && x.Model.ConferenceParticipantsData.HasAccompanyingExhibition == true
            );

        //RuleFor(x => x.Model.ConferenceParticipantsData!.SpeakersCount)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("SpeakersCount")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .When(x => x.Model.ConferenceParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        When(
            x => x.Model.ConferenceParticipantsData?.HasEventSponsors == true,
            () =>
            {
                RuleFor(x => x.Model.ConferenceParticipantsData!.SummitSponsors)
                    .Must(list => list != null && list.Any())
                    .WithName("ConferenceSponsors")
                    .WithMessage(ErrorMessages.RequiredInput);

                RuleForEach(x => x.Model.ConferenceParticipantsData!.SummitSponsors)
                    .ChildRules(sponsor =>
                    {
                        sponsor.RuleFor(s => s.SponsorName).NotEmpty().WithMessage("SponsorName");

                        sponsor.RuleFor(s => s.SponsorshipCategory).NotEmpty().WithMessage("SponsorshipCategory");
                    });
            }
        );

        RuleFor(x => x.Model.ConferenceParticipantsData!.SummitTargetEntities)
            .NotNull()
            .NotEmpty()
            .WithName("ConferenceTargetEntities")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.ConferenceParticipantsData != null
                && x.Model.ConferenceParticipantsData.OtherTargetEntity == null
            );

        RuleFor(x => x.Model.SummitSpeakersParticipants)
            .NotNull()
            .WithName("ConferenceSpeakersParticipants")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitSpeakersParticipants.LocalMaleSpeakersCount)
            .NotNull()
            .NotEmpty()
            .WithName("LocalMaleSpeakersCount")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitSpeakersParticipants.LocalFemaleSpeakersCount)
            .NotNull()
            .NotEmpty()
            .WithName("LocalFemaleSpeakersCount");

        RuleFor(x => x.Model.SummitSpeakersParticipants.InternationalMaleSpeakersCount)
            .NotNull()
            .NotEmpty()
            .WithName("InternationalMaleSpeakersCount")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitSpeakersParticipants.InternationalFemaleSpeakersCount)
            .NotNull()
            .NotEmpty()
            .WithName("InternationalFemaleSpeakersCount")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitSpeakersParticipants.ParticipatingCountriesCountForSpeakerOrSponsor)
            .NotNull()
            .NotEmpty()
            .WithName("ParticipatingCountriesCountForSpeakerOrSponsor")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitSpeakersParticipants.SummitParticipatingCountries)
            .NotNull()
            .NotEmpty()
            .WithName("ConferenceParticipatingCountries")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitSpeakersParticipants.ExternalSpeakersDocId)
            .NotNull()
            .NotEmpty()
            .WithName("ExternalSpeakersDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitSpeakersParticipants.HasExternalSpeakers == true);

        //RuleFor(x => x.Model.ConferenceParticipantsData!.ExhibitionAssociatedLecturesAndWorkshops)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("ExhibitionAssociatedLecturesAndWorkshops")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .When(x => x.Model.ConferenceParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        RuleFor(x => x.Model.ConferenceParticipantsData!.SummitSideEvent)
            .NotNull()
            .NotEmpty()
            .WithName("ConferenceSideEvent")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.ConferenceParticipantsData?.HasAccompanyingEvents == true);

        RuleForEach(x => x.Model.ConferenceParticipantsData!.SummitSideEvent)
            .ChildRules(sponsor =>
            {
                sponsor.RuleFor(s => s.Name).NotEmpty().WithMessage("ConferenceSideEventName");

                sponsor.RuleFor(s => s.Description).NotEmpty().WithMessage("ConferenceSideEventDescription");
            });

        //RuleFor(x => x.Model.ConferenceParticipantsData!.prod)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("CommercialProduct")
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
                    if (request.Model?.SummitPlace?.IsLocationCategoryPermenant != true)
                        return true;

                    var hallIds = request.Model.SummitPlace?.Halls?.Select(h => h.FKHallId).Distinct().ToList();
                    if (hallIds == null || hallIds.Count == 0)
                        return true;

                    var halls = await hallRepository.GetWithIncludesAndConditionAsync(h => hallIds.Contains(h.Id));
                    var totalCapacity = halls.Sum(h => h.Capacity);

                    var local = request.Model.SummitAttendance?.LocalAttendeesNumber ?? 0;
                    var international = request.Model.SummitAttendance?.InternationalAttendeesNumber ?? 0;
                    var totalVisitors = local + international;

                    return totalCapacity >= totalVisitors;
                }
            )
            .WithMessage(
                ErrorMessages.TOTAL_HALL_CAPACITY_MUST_BE_GREATER_THAN_OR_EQUAL_LOCAL_AND_INTERNATIONAL_VISITORS
            )
            .When(x => x.Model?.SummitPlace?.IsLocationCategoryPermenant == true);
        #endregion
    }
}
