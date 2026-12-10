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

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Update;

public class UpdateInformativeValidator : AbstractValidator<UpdateInformativeCommand>
{
    public UpdateInformativeValidator(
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

        RuleFor(x => x.Model.InformativeMainData.NameAr)
            .NotNull()
            .NotEmpty()
            .WithName("NameAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => !string.IsNullOrWhiteSpace(x.Model.InformativeMainData.NameAr));

        RuleFor(x => x.Model.InformativeMainData.NameEn)
            .NotNull()
            .NotEmpty()
            .WithName("NameEn")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => !string.IsNullOrWhiteSpace(x.Model.InformativeMainData.NameEn));

        RuleFor(x => x.Model.InformativeMainData.Description)
            .NotNull()
            .NotEmpty()
            .WithName("Description")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => !string.IsNullOrWhiteSpace(x.Model.InformativeMainData.Description));

        RuleFor(x => x.Model.InformativeMainData.DescriptionAr)
            .NotNull()
            .NotEmpty()
            .WithName("DescriptionAr")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => !string.IsNullOrWhiteSpace(x.Model.InformativeMainData.DescriptionAr));

        RuleFor(x => x.Model.InformativeMainData.Goals).NotNull().NotEmpty().WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => (int)x.Model.InformativeAttendance.LocalAttendeesNumber)
            .NotNull()
            .NotEmpty()
            .WithName("LocalAttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            //.InclusiveBetweenWithMessage(501, 1000, ErrorMessages.MUST_BE_BETWEEN_RANGE)
            .When(x => x.Model.InformativeAttendance.LocalAttendeesNumber is not null);

        RuleFor(x => (int)x.Model.InformativeAttendance.InternationalAttendeesNumber)
            .NotNull()
            .GreaterThanOrEqualTo(0)
            .WithName("InternationalAttendeesNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            //.InclusiveBetweenWithMessage(40, 1000, ErrorMessages.MUST_BE_BETWEEN_RANGE)
            .When(x => x.Model.InformativeAttendance.InternationalAttendeesNumber is not null);

        RuleFor(x => x.Model.InformativeAttendance.InformativeTargetGroups)
            .NotNull()
            .NotEmpty()
            .WithName("InformativeTargetGroups")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => x.Model.InformativeAttendance.GroupName == null);

        RuleFor(x => x.Model.InformativeAttendance.GroupName)
            .NotNull()
            .NotEmpty()
            .WithName("GroupName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.InformativeAttendance.InformativeTargetGroups == null
                || !x.Model.InformativeAttendance.InformativeTargetGroups.Any()
            );

        RuleFor(x => x.Model.InformativeAttendance.InformativePaymentMethods)
            .NotNull()
            .NotEmpty()
            .WithName("InformativePaymentMethods")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                x.Model.InformativeAttendance.OtherPaymentMethod == null && x.Model.InformativeAttendance.HasFees
            );

        RuleFor(x => x.Model.InformativeAttendance.OtherPaymentMethod)
            .NotNull()
            .NotEmpty()
            .WithName("OtherPaymentMethod")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x =>
                (
                    x.Model.InformativeAttendance.InformativePaymentMethods == null
                    || !x.Model.InformativeAttendance.InformativeTargetGroups.Any()
                ) && x.Model.InformativeAttendance.HasFees
            );

        RuleFor(x => x.Model.InformativeDate.IssueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("IssueDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativeDate.DueDateGregorian)
            .NotNull()
            .NotEmpty()
            .WithName("DueDate")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativeDate.DueDateGregorian.Value.Date)
            .GreaterThanOrEqualTo(x => x.Model.InformativeDate.IssueDateGregorian.Value.Date)
            .WithMessage(ErrorMessages.DUE_DATE_MUST_BE_GREATER_THAN_ISSUE_DATE)
            .When(x =>
                x.Model.InformativeDate.IssueDateGregorian != null && x.Model.InformativeDate.DueDateGregorian != null
            );

        RuleFor(x => x.Model.InformativeDate.TimeFrom)
            .NotNull()
            .NotEmpty()
            .WithName("TimeFrom")
            .WithMessage(ErrorMessages.RequiredInput);
        RuleFor(x => x.Model.InformativeDate.TimeTo)
            .NotNull()
            .NotEmpty()
            .WithName("TimeTo")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativeEventManager.NumberOfTemporaryJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfTemporaryJobs")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativeEventManager.NumberOfPermanentJobs)
            .NotNull()
            .NotEmpty()
            .WithName("NumberOfPermanentJobs")
            .WithMessage(ErrorMessages.RequiredInput);
        RuleFor(x => x.Model.InformativeEventManager.FKEventManagerId)
            .NotNull()
            .NotEmpty()
            .WithName("FKEventManagerId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativeEventManager.AuthorizationLetterAttachmentDocId)
            .NotNull()
            .NotEmpty()
            .WithName("AuthorizationLetterAttachmentDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativeEventManager.IsEventOwnerGovernmentOrOther);

        RuleFor(x => x.Model.InformativeEventManager.OwnerEntityName)
            .NotNull()
            .NotEmpty()
            .WithName("OwnerEntityName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)!x.Model.InformativeEventManager.IsInsideKingdom);

        RuleFor(x => x.Model.InformativeEventManager.BusinessActivity)
            .NotNull()
            .NotEmpty()
            .WithName("BusinessActivity")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)!x.Model.InformativeEventManager.IsInsideKingdom);

        RuleFor(x => x.Model.InformativeEventManager.ResponsiblePersonName)
            .NotNull()
            .NotEmpty()
            .WithName("ResponsiblePersonName")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)!x.Model.InformativeEventManager.IsInsideKingdom);

        RuleFor(x => x.Model.InformativeEventManager.MobileNumber)
            .NotNull()
            .NotEmpty()
            .WithName("MobileNumber")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)!x.Model.InformativeEventManager.IsInsideKingdom);

        RuleFor(x => x.Model.InformativeEventManager.Email)
            .NotNull()
            .NotEmpty()
            .WithName("Email")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)!x.Model.InformativeEventManager.IsInsideKingdom);

        RuleFor(x => x.Model.InformativePlace.FKLocationCategoryId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationCategoryId")
            .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativePlace.FKRegionId)
            .NotNull()
            .NotEmpty()
            .WithName("FKRegionId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.FKCityId)
            .NotNull()
            .NotEmpty()
            .WithName("FKCityId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);
        //RuleFor(x => x.Model.InformativePlace.NumberOfDisplayAreas)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("NumberOfDisplayAreas")
        //    .WithMessage(ErrorMessages.RequiredInput);

        RuleFor(x => x.Model.InformativePlace.Neighborhood)
            .NotNull()
            .NotEmpty()
            .WithName("Neighborhood")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => (bool)!x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.Street)
            .NotNull()
            .NotEmpty()
            .WithName("Street")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.TEXT, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => (bool)!x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.LocationDescription)
            .NotNull()
            .NotEmpty()
            .WithName("LocationDescription")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DESC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => (bool)!x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.LocationLink)
            .NotNull()
            .NotEmpty()
            .WithName("LocationLink")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => (bool)!x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.FKLocationId)
            .NotNull()
            .NotEmpty()
            .WithName("FKLocationId")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.NumberRegions)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.AmountOfRentedSpace)
            .NotNull()
            .NotEmpty()
            .WithName("AmountOfRentedSpace")
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        //RuleFor(x => x.Model.InformativePlace.WorkplanDocId)
        //    .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
        //    .WithName("WorkplanDocId");

        RuleFor(x => x.Model.InformativePlace.BokkEventLocationDocId)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("BokkEventLocationDocId")
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.ProductOwnershipDocId)
            .NotNull()
            .NotEmpty()
            .WithName("ProductOwnershipDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS);

        //RuleFor(x => x.Model.InformativePlace.GeneralEventPlanDocId)
        //    .NotNull()
        //    .NotEmpty()
        //    .WithName("GeneralEventPlanDocId")
        //    .WithMessage(ErrorMessages.RequiredInput)
        //    .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
        //    .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.EventLayoutDocId)
            .NotNull()
            .NotEmpty()
            .WithName("EventLayoutDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => (bool)!x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.MunicipalLicenseDocId)
            .NotNull()
            .NotEmpty()
            .WithName("MunicipalLicenseDocId")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaxLengthWithMessage((int)MaxLength.DOC, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .When(x => (bool)!x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.Halls)
            .NotNull()
            .NotEmpty()
            .WithMessage(ErrorMessages.RequiredInput)
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        RuleFor(x => x.Model.InformativePlace.EventLayoutDocId)
            .MaxLengthWithMessage(1000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("EventLayoutDocId")
            .When(x => !string.IsNullOrWhiteSpace(x.Model.InformativePlace.EventLayoutDocId));

        RuleFor(x => x.Model.InformativePlace.MunicipalLicenseDocId)
            .MaxLengthWithMessage(1000, ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WithName("MunicipalLicenseDocId")
            .When(x => !string.IsNullOrWhiteSpace(x.Model.InformativePlace.MunicipalLicenseDocId));

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());

        this.RuleForApplicantNotesWhenPendingCompletionOfRequirements(
            x => x.Model.RequestNumber,
            x => x.Model.TermsAndConditionsAgreement?.ApplicantNotesOnRequest,
            applicationInboxRequestRepository
        );

        #region Bussiness validations


        RuleFor(x => x.Model.InformativeMainData.ProductServiceType)
            .NotNull()
            .NotEmpty()
            .WithName("ProductServiceType")
            .WithMessage(ErrorMessages.RequiredInput)
            .Must(list => list.Count <= 7)
            .WithMessage(ErrorMessages.PRODUCT_SERVICE_TYPE_MUST_BE_LESS_THAN_OR_EQUAL_7);

        RuleFor(x => x)
            .MustAsync(
                async (request, cancellationToken) =>
                {
                    var hallIds = request.Model.InformativePlace.Halls.Select(h => h.FKHallId).Distinct().ToList();

                    var halls = await hallRepository.GetWithIncludesAndConditionAsync(h => hallIds.Contains(h.Id));

                    var totalCapacity = halls.Sum(h => h.Capacity);

                    var local = request.Model.InformativeAttendance?.LocalAttendeesNumber ?? 0;
                    var international = request.Model.InformativeAttendance?.InternationalAttendeesNumber ?? 0;
                    var totalVisitors = local + international;

                    return totalCapacity >= totalVisitors;
                }
            )
            .WithMessage(
                ErrorMessages.TOTAL_HALL_CAPACITY_MUST_BE_GREATER_THAN_OR_EQUAL_LOCAL_AND_INTERNATIONAL_VISITORS
            )
            .When(x => (bool)x.Model.InformativePlace.IsLocationCategoryPermenant);

        #endregion
    }
}
