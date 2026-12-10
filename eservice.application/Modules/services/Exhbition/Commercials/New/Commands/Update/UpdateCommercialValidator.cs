using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Update;

public class UpdateCommercialValidator : AbstractValidator<UpdateCommercialCommand>
{
    public UpdateCommercialValidator(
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

        RuleFor(x => x.Model.CommercialClassificationAndTitle.FKServiceId)
            .NotNull()
            .NotEmpty()
            .WithName("FKServiceId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialClassificationAndTitle)
            .NotNull()
            .WithName("CommercialClassificationAndTitle")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.NameAr)
            .NotNull()
            .NotEmpty()
            .WithName("NameAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.NameAr)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.NameEn)
            .NotNull()
            .NotEmpty()
            .WithName("NameEn")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.NameEn)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.Description)
            .NotNull()
            .NotEmpty()
            .WithName("Description")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.Description)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.DescriptionAr)
            .NotNull()
            .NotEmpty()
            .WithName("DescriptionAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.DescriptionAr)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.Goals)
            .NotNull()
            .NotEmpty()
            .WithName("Goals")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialClassificationAndTitle != null);

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.Vision)
            .NotNull()
            .NotEmpty()
            .WithName("Vision")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage(4000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.Vision)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.Message)
            .NotNull()
            .NotEmpty()
            .WithName("Message")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage(4000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.Message)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.ShortName)
            .NotNull()
            .NotEmpty()
            .WithName("ShortName")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.ShortName)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.Website)
            .NotNull()
            .NotEmpty()
            .WithName("Website")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x =>
                x.Model.CommercialClassificationAndTitle != null
                && !string.IsNullOrWhiteSpace(x.Model.CommercialClassificationAndTitle.Website)
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.CommercialInternationalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialInternationalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialClassificationAndTitle!.IsRepeated == true
                && x.Model.CommercialClassificationAndTitle!.CommercialLocalPreviousEventLocation == null
            );

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.CommercialLocalPreviousEventLocation)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialLocalPreviousEventLocation")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialClassificationAndTitle!.IsRepeated == true
                && x.Model.CommercialClassificationAndTitle!.CommercialInternationalPreviousEventLocation == null
            );

        RuleFor(x => x.Model.CommercialAttendance)
            .NotNull()
            .WithName("CommercialAttendance")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => (int)x.Model.CommercialAttendance!.LocalAttendeesNumber)
            .NotNull()
            .NotEmpty()
            .WithName("LocalAttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialAttendance?.LocalAttendeesNumber is not null);

        RuleFor(x => (int)x.Model.CommercialAttendance!.InternationalAttendeesNumber)
            .NotNull()
            .GreaterThanOrEqualTo(0)
            .WithName("InternationalAttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialAttendance?.InternationalAttendeesNumber is not null);

        RuleFor(x => x.Model.CommercialParticipantsData!.CommercialTargetEntities)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialTargetEntities")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialParticipantsData != null
                && x.Model.CommercialParticipantsData.OtherTargetEntity == null
            );

        RuleFor(x => x.Model.CommercialAttendance!.GroupName)
            .NotNull()
            .NotEmpty()
            .WithName("GroupName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialAttendance != null
                && (
                    x.Model.CommercialParticipantsData.CommercialTargetEntities == null
                    || !x.Model.CommercialParticipantsData.CommercialTargetEntities.Any()
                )
            );

        RuleFor(x => x.Model.CommercialAttendance!.CommercialTargetGroups)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialTargetGroups")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialAttendance != null && x.Model.CommercialAttendance.GroupName == null);

        RuleFor(x => x.Model.CommercialDate)
            .NotNull()
            .WithName("CommercialDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialDate!.IssueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("IssueDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialDate!.DueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("DueDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialDate!.DueDateGregorian.Value.Date)
            .GreaterThanOrEqualTo(x => x.Model.CommercialDate!.IssueDateGregorian.Value.Date)
            .WithMessage(ErrorMessages.DUE_DATE_MUST_BE_GREATER_THAN_ISSUE_DATE)
            .When(x =>
                x.Model.CommercialDate?.IssueDateGregorian != null && x.Model.CommercialDate?.DueDateGregorian != null
            );

        RuleFor(x => x.Model.CommercialDate!.TimeFrom)
            .NotNull()
            .NotEmpty()
            .WithName("TimeFrom")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialDate!.TimeTo)
            .NotNull()
            .NotEmpty()
            .WithName("TimeTo")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialOwnerAndStaff)
            .NotNull()
            .WithName("CommercialOwnerAndStaff")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.FKEventManagerId)
            .NotNull()
            .NotEmpty()
            .WithName("FKEventManagerId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.NumberOfTemporaryJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfTemporaryJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.NumberOfPermanentJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfPermanentJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.AuthorizationLetterAttachmentDocId)
            .NotNull()
            .NotEmpty()
            .WithName("AuthorizationLetterAttachmentDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialOwnerAndStaff != null
                && (bool)x.Model.CommercialOwnerAndStaff.IsEventOwnerGovernmentOrOther
            );

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.OwnerEntityName)
            .NotNull()
            .NotEmpty()
            .WithName("OwnerEntityName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialOwnerAndStaff != null && (bool)!x.Model.CommercialOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.BusinessActivity)
            .NotNull()
            .NotEmpty()
            .WithName("BusinessActivity")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialOwnerAndStaff != null && (bool)!x.Model.CommercialOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.ResponsiblePersonName)
            .NotNull()
            .NotEmpty()
            .WithName("ResponsiblePersonName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialOwnerAndStaff != null && (bool)!x.Model.CommercialOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.MobileNumber)
            .NotNull()
            .NotEmpty()
            .WithName("MobileNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialOwnerAndStaff != null && (bool)!x.Model.CommercialOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.CommercialOwnerAndStaff!.Email)
            .NotNull()
            .NotEmpty()
            .WithName("Email")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.CommercialOwnerAndStaff != null && (bool)!x.Model.CommercialOwnerAndStaff.IsInsideKingdom
            );

        RuleFor(x => x.Model.CommercialPlace)
            .NotNull()
            .WithName("CommercialPlace")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialPlace!.FKLocationCategoryId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationCategoryId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialPlace!.FKRegionId)
            .NotNull()
            .NotEmpty()
            .WithName("FKRegionId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.FKCityId)
            .NotNull()
            .NotEmpty()
            .WithName("FKCityId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.Neighborhood)
            .NotNull()
            .NotEmpty()
            .WithName("Neighborhood")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.CommercialPlace != null && (bool)!x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.Street)
            .NotNull()
            .NotEmpty()
            .WithName("Street")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.CommercialPlace != null && (bool)!x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.LocationDescription)
            .NotNull()
            .NotEmpty()
            .WithName("LocationDescription")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.CommercialPlace != null && (bool)!x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.LocationLink)
            .NotNull()
            .NotEmpty()
            .WithName("LocationLink")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.CommercialPlace != null && (bool)!x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.FKLocationId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.NumberRegions)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.AmountOfRentedSpace)
            .NotNull()
            .NotEmpty()
            .WithName("AmountOfRentedSpace")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.WorkplanDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("WorkplanDocId")
            .When(x =>
                x.Model.CommercialPlace != null && !string.IsNullOrWhiteSpace(x.Model.CommercialPlace.WorkplanDocId)
            );

        RuleFor(x => x.Model.CommercialPlace!.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x =>
                x.Model.CommercialPlace != null
                && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant
                && !string.IsNullOrWhiteSpace(x.Model.CommercialPlace.BokkEventLocationDocId)
            );

        //RuleFor(x => x.Model.CommercialPlace!.GeneralEventPlanDocId)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("GeneralEventPlanDocId")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
        //    .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.EventLayoutDocId)
            .NotNull()
            .NotEmpty()
            .WithName("EventLayoutDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.CommercialPlace != null && (bool)!x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.MunicipalLicenseDocId)
            .NotNull()
            .NotEmpty()
            .WithName("MunicipalLicenseDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => x.Model.CommercialPlace != null && (bool)!x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialPlace!.Halls)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialPlace != null && (bool)x.Model.CommercialPlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.CommercialParticipantsData)
            .NotNull()
            .WithName("CommercialParticipantsData")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.EventLocalOccurrencesPerYear)
            .NotNull()
            .NotEmpty()
            .WithName("EventLocalOccurrencesPerYear")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData != null);

        RuleFor(x => x.Model.CommercialClassificationAndTitle!.EventUInternationalOccurrencesPerYear)
            .NotNull()
            .NotEmpty()
            .WithName("EventUInternationalOccurrencesPerYear")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData != null);

        RuleFor(x => x.Model.CommercialParticipantsData!.InternationalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("InternationalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData != null);

        RuleFor(x => x.Model.CommercialParticipantsData!.LocalParticipantsCount)
            .NotNull()
            .NotEmpty()
            .WithName("LocalParticipantsCount")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData != null);

        //RuleFor(x => x.Model.CommercialParticipantsData!.SpeakersCount)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("SpeakersCount")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .When(x => x.Model.CommercialParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        RuleFor(x => x.Model.CommercialParticipantsData!.ExhibitionAssociatedLecturesAndWorkshops)
            .NotNull()
            .NotEmpty()
            .WithName("ExhibitionAssociatedLecturesAndWorkshops")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData?.HasAssociatedLecturesOrWorkshops == true);

        RuleFor(x => x.Model.CommercialParticipantsData!.CommercialSideEvent)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialSideEvent")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData?.HasAccompanyingEvents == true);

        RuleFor(x => x.Model.CommercialParticipantsData!.CommercialSponsors)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialSponsors")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.CommercialParticipantsData?.HasEventSponsors == true);

        RuleFor(x => x.Model.CommercialParticipantsData!.CommercialProduct)
            .NotNull()
            .NotEmpty()
            .WithName("CommercialProduct")
            .WithMessage(ErrorMessages.RequiredInput);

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
                    if (request.Model?.CommercialPlace?.IsLocationCategoryPermenant != true)
                        return true;

                    var hallIds = request.Model.CommercialPlace?.Halls?.Select(h => h.FKHallId).Distinct().ToList();
                    if (hallIds == null || hallIds.Count == 0)
                        return true;

                    var halls = await hallRepository.GetWithIncludesAndConditionAsync(h => hallIds.Contains(h.Id));
                    var totalCapacity = halls.Sum(h => h.Capacity);

                    var local = request.Model.CommercialAttendance?.LocalAttendeesNumber ?? 0;
                    var international = request.Model.CommercialAttendance?.InternationalAttendeesNumber ?? 0;
                    var totalVisitors = local + international;

                    return totalCapacity >= totalVisitors;
                }
            )
            .WithMessage(
                ErrorMessages.TOTAL_HALL_CAPACITY_MUST_BE_GREATER_THAN_OR_EQUAL_LOCAL_AND_INTERNATIONAL_VISITORS
            )
            .When(x => x.Model?.CommercialPlace?.IsLocationCategoryPermenant == true);
        #endregion
    }
}
