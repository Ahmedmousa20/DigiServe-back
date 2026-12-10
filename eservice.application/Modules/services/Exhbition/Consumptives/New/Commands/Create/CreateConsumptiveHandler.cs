using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Create;

public class CreateConsumptiveHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Consumptive> ConsumptiveRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IApplicationRequestSharedService applicationRequestSharedService,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IMediator mediator,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateConsumptiveCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateConsumptiveCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Consumptive = await CreateConsumptiveEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Consumptive,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        await StartWorkflowAsync(inbox, Consumptive, cancellationToken);

        // Allocated as late as possible: it locks the CP/CT sequence until this transaction commits.
        await AssignApplicationNumberAsync(request, inbox, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateConsumptiveModel
        {
            ConsumptiveClassificationAndTitle = mapper.Map<ConsumptiveClassificationAndTitleModel>(Consumptive),
            ConsumptiveAttendance = mapper.Map<ConsumptiveAttendanceModel>(Consumptive),
            ConsumptiveDate = mapper.Map<ConsumptiveDateModel>(Consumptive),
            ConsumptiveOwnerAndStaff = mapper.Map<ConsumptiveOwnerAndStaffModel>(Consumptive),
            ConsumptivePlace = mapper.Map<ConsumptivePlaceModel>(Consumptive),
            ConsumptiveParticipantsData = mapper.Map<ConsumptiveParticipantsDataModel>(Consumptive),
            ServiceAttachmentModel = request.Model.ServiceAttachmentModel,
        };

        #region cron job
        await ApplicationInboxRequestSubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber }
        );
        #endregion

        #region response
        var applicant = await userProfileRepository.GetUserNamesAsync(userContext.ProfileId.Value, cancellationToken);
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        result.FullNameAr = applicant.FullNameAr;
        result.FullNameEn = applicant.FullNameEn;
        return result;
        #endregion
    }

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        Consumptive consumptive,
        CancellationToken cancellationToken = default
    )
    {
        var isNeedCivilDefenseBeforeLicenseIssued =
            consumptive.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                consumptive.FKLocationCategoryId.Value,
                cancellationToken
            );
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                isgovenmental,
                nameof(ServiceType.Consumptive),
                RequestProcessType.New,
                true,
                false,
                consumptive.IsEventHeldOnSeparateDays.HasValue && consumptive.IsEventHeldOnSeparateDays.Value,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        consumptive.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Consumptive> CreateConsumptiveEntityAsync(
        CreateConsumptiveCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var Consumptive = new Consumptive();
        mapper.Map(request.Model.ConsumptiveAttendance, Consumptive);
        mapper.Map(request.Model.ConsumptiveOwnerAndStaff, Consumptive);
        mapper.Map(request.Model.ConsumptiveClassificationAndTitle, Consumptive);
        mapper.Map(request.Model.ConsumptivePlace, Consumptive);
        mapper.Map(request.Model.ConsumptiveDate, Consumptive);
        mapper.Map(request.Model.ConsumptiveParticipantsData, Consumptive);
        mapper.Map(request.Model.TermsAndConditionsAgreement, Consumptive);

        Consumptive.RequestNumber = ServiceType.Consumptive.GenerateRequestNumber();
        Consumptive.FKLinkedAccountId = linkedAccount.Id;
        Consumptive.ProcessInstanceId = Guid.NewGuid().ToString();

        if (Consumptive.IsEventHeldOnSeparateDays == true)
        {
            Consumptive.IssueDateGregorian = null;
            Consumptive.IssueDateHijri = null;
            Consumptive.DueDateGregorian = null;
            Consumptive.DueDateHijri = null;
        }

        await ConsumptiveRepository.AddAsync(Consumptive);
        return Consumptive;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateConsumptiveCommand request,
        Consumptive Consumptive,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var existing = await applicationRequestSharedService.IsExistingRequestAsync(
            request.Model.RequestNumber,
            cancellationToken
        );
        if (existing)
        {
            await applicationRequestSharedService.RemoveDraftIfExistsAsync(
                request.Model.RequestNumber,
                cancellationToken
            );
            if (request.Model.RequestNumber is not null)
            {
                Consumptive.RequestNumber = request.Model.RequestNumber;
                ConsumptiveRepository.Update(Consumptive);
            }

            return await UpdateExistingInboxAsync(request, Consumptive, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, Consumptive, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = 0,
                LocalAttendeesNumber = Consumptive.AttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateConsumptiveCommand request,
        Consumptive Consumptive,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(Consumptive.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(Consumptive.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            Consumptive.FKLocationId,
            cancellationToken
        );
        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        inbox.ShortName = Consumptive.NameEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)RequestProcessType.New;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupAr;
        inbox.FKServiceId = service.Id;
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkCompanyId = userContext.CompanyId!.Value;
        inbox.IssueDateHijri = request.Model.ConsumptiveDate.IssueDateHijri;
        inbox.DueDateHijri = request.Model.ConsumptiveDate.DueDateHijri;
        inbox.IssueDateGregorian = request.Model.ConsumptiveDate.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.ConsumptiveDate.DueDateGregorian;
        inbox.FkCityId = Consumptive.FKCityId;
        inbox.FkRegionId = Consumptive.FKRegionId;
        // null for a temporary location (GetLocationAsync returns an empty entity with Id 0 then)
        inbox.FkLocationId = Consumptive.FKLocationId;
        inbox.FkLocationCategoryId = request.Model.ConsumptivePlace.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    /// <summary>
    /// A new request gets a fresh number. A submitted draft keeps the number it already holds unless its prefix no
    /// longer matches the location category, in either direction: a draft saved as "CT" completed with a permanent
    /// location becomes "CP", and a draft saved as "CP" completed with a temporary location becomes "CT".
    /// </summary>
    private async Task AssignApplicationNumberAsync(
        CreateConsumptiveCommand request,
        ApplicationInboxRequest inbox,
        CancellationToken cancellationToken
    )
    {
        var locationCategory = (LocationCategory?)request.Model.ConsumptivePlace.FKLocationCategoryId;
        var prefix = ServiceType.Consumptive.GetPrefix(ApplicationProcessType.New, locationCategory);
        if (inbox.ApplicationNumber?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true)
            return;

        // In-transaction allocation: a CP/CT number freed by a draft that switched prefix is reused, not skipped.
        inbox.ApplicationNumber = await applicationNumberService.NextInTransactionAsync(
            ServiceType.Consumptive,
            ApplicationProcessType.New,
            locationCategory,
            cancellationToken: cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateConsumptiveCommand request,
        Consumptive Consumptive,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(Consumptive.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(Consumptive.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            Consumptive.FKLocationId,
            cancellationToken
        );
        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        var inbox = new ApplicationInboxRequest
        {
            // ApplicationNumber is assigned by AssignApplicationNumberAsync after the workflow has started.
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = Consumptive.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = request.Model.ConsumptiveClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Consumptive,
            IssueDateGregorian = request.Model.ConsumptiveDate.IssueDateGregorian,
            DueDateGregorian = request.Model.ConsumptiveDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.ConsumptivePlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.ConsumptivePlace.LocationDescription,
            FkCityId = request.Model.ConsumptivePlace.FKCityId,
            FkLocationId = request.Model.ConsumptivePlace.FKLocationId,
            FkRegionId = request.Model.ConsumptivePlace.FKRegionId,
            NameAr = request.Model.ConsumptiveClassificationAndTitle.NameAr,
            NameEn = request.Model.ConsumptiveClassificationAndTitle.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessId = (int)RequestProcessType.New,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            FkCompanyId = userContext.CompanyId!.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            FkLocationCategoryId = request.Model.ConsumptivePlace.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateConsumptiveCommand request,
        ApplicationInboxRequest inbox,
        CancellationToken cancellationToken
    )
    {
        var terms = request.Model.TermsAndConditionsAgreement;

        if (
            terms?.AddedToElectronicPortalCalendar != true
            || terms.CalenderDocs is null
            || terms.CalenderDocs.Count == 0
        )
            return;

        await mediator.Send(
            new CreateServicesCalenderCommand(
                new CreateServicesCalenderModel
                {
                    FkRequestId = inbox.Id,
                    RequestNumber = inbox.RequestNumber,
                    Docs = terms.CalenderDocs,
                    CalenderDeclaration = terms.CalenderDeclaration,
                }
            ),
            cancellationToken
        );
    }
}
