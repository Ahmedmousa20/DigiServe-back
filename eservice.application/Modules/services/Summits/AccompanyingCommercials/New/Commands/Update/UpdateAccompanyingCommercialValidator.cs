using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using services.Modules.services.Validations;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Update;

public class UpdateAccompanyingCommercialValidator : AbstractValidator<UpdateAccompanyingCommercialCommand>
{
    public UpdateAccompanyingCommercialValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IApplicantDraftRepository applicantDraftRepository,
        IGenericRepository<Hall> hallRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var processInstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            req.Model.RequestNumber,
                            ct
                        );
                    return await workflowService.GuranteeMessageExistAsync(
                        new FireFlowableMessageContract()
                        {
                            MessageType = FlowableMessage.CitizenUpdated,
                            ProcessInstanceId = processInstanceId,
                        },
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());

        this.RuleForApplicantNotesWhenPendingCompletionOfRequirements(
            x => x.Model.RequestNumber,
            x => x.Model.TermsAndConditionsAgreement?.ApplicantNotesOnRequest,
            applicationInboxRequestRepository
        );

        RuleFor(x => x.Model).NotNull().WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle.FKServiceId)
            .NotNull()
            .NotEmpty()
            .WithName("FKServiceId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle)
            .NotNull()
            .WithName("SummitClassificationAndTitle")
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

        RuleFor(x => x.Model.SummitClassificationAndTitle!.Website)
            .NotNull()
            .NotEmpty()
            .WithName("Website")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.SummitClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.SummitClassificationAndTitle.Website)
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("AccompanyingCommercialInternationalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation == null
            );

        RuleFor(x => x.Model.SummitClassificationAndTitle!.SummitLocalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("AccompanyingCommercialLocalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitClassificationAndTitle!.IsRepeated == true
                && x.Model.SummitClassificationAndTitle!.SummitInternationalPreviousEventLocation == null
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

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.SummitSideEvent)
            .NotNull()
            .NotEmpty()
            .WithName("SummitSideEvent")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData?.HasAccompanyingEvents == true);

        RuleFor(x => x.Model.SummitAttendance!.GroupName)
            .NotNull()
            .NotEmpty()
            .WithName("GroupName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitAttendance != null
                && (
                    x.Model.SummitAttendance!.SummitTargetGroups == null
                    || !x.Model.SummitAttendance!.SummitTargetGroups.Any()
                )
            );

        RuleFor(x => x.Model.SummitAttendance!.SummitTargetGroups)
            .NotNull()
            .NotEmpty()
            .WithName("SummitTargetGroups")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.SummitAttendance != null && x.Model.SummitAttendance.GroupName == null);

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

        RuleFor(x => x.Model.SummitOwnerAndStaff!.FKEventManagerId)
            .NotNull()
            .NotEmpty()
            .WithName("FKEventManagerId")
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

        RuleFor(x => x.Model.SummitOwnerAndStaff!.AuthorizationLetterAttachmentDocId)
            .NotNull()
            .NotEmpty()
            .WithName("AuthorizationLetterAttachmentDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitOwnerAndStaff != null && (bool)x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther
            );

        RuleFor(x => x.Model.SummitOwnerAndStaff!.OwnerEntityName)
            .NotNull()
            .NotEmpty()
            .WithName("OwnerEntityName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitOwnerAndStaff != null
                && (bool)x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther
                && (bool)!x.Model.SummitOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.SummitOwnerAndStaff!.BusinessActivity)
            .NotNull()
            .NotEmpty()
            .WithName("BusinessActivity")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitOwnerAndStaff != null
                && (bool)x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther
                && (bool)!x.Model.SummitOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.SummitOwnerAndStaff!.ResponsiblePersonName)
            .NotNull()
            .NotEmpty()
            .WithName("ResponsiblePersonName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitOwnerAndStaff != null
                && (bool)x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther
                && (bool)!x.Model.SummitOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.SummitOwnerAndStaff!.MobileNumber)
            .NotNull()
            .NotEmpty()
            .WithName("MobileNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitOwnerAndStaff != null
                && (bool)x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther
                && (bool)!x.Model.SummitOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.SummitOwnerAndStaff!.Email)
            .NotNull()
            .NotEmpty()
            .WithName("Email")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.SummitOwnerAndStaff != null
                && (bool)x.Model.SummitOwnerAndStaff.IsEventOwnerGovernmentOrOther
                && (bool)!x.Model.SummitOwnerAndStaff.IsInsideKingdom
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

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData)
            .NotNull()
            .WithName("AccompanyingCommercialParticipantsData")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.SummitClassificationAndTitle!.EventLocalOccurrencesPerYear)
            .NotNull()
            .NotEmpty()
            .WithName("EventLocalOccurrencesPerYear")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData != null);

        RuleFor(x => x.Model.SummitClassificationAndTitle!.EventUInternationalOccurrencesPerYear)
            .NotNull()
            .NotEmpty()
            .WithName("EventUInternationalOccurrencesPerYear")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData != null);

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.InternationalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("InternationalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData != null);

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.LocalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("LocalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData != null);

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.SpeakersCount)
            .NotNull()
            .NotEmpty()
            .WithName("SpeakersCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.ExhibitionAssociatedLecturesAndWorkshops)
            .NotNull()
            .NotEmpty()
            .WithName("ExhibitionAssociatedLecturesAndWorkshops")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.SummitSideEvent)
            .NotNull()
            .NotEmpty()
            .WithName("AccompanyingCommercialSideEvent")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData?.HasAccompanyingEvents == true);

        RuleFor(x => x.Model.AccompanyingCommercialParticipantsData!.SummitSideEvent)
            .NotNull()
            .NotEmpty()
            .WithName("AccompanyingCommercialSponsors")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.AccompanyingCommercialParticipantsData?.HasEventSponsors == true);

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
