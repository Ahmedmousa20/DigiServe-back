using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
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
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Create;

public class CreateConsumptiveHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Commercial> commercialRepository,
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
) : IRequestHandler<CreateCommercialCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateCommercialCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var commercial = await CreateCommercialEntityAsync(
            request,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            commercial,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        commercial.ProcessInstanceId = Guid.NewGuid().ToString();
        await StartWorkflowAsync(inbox, commercial, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateCommercialModel
        {
            CommercialClassificationAndTitle = mapper.Map<CommercialClassificationAndTitleModel>(
                commercial
            ),
            CommercialAttendance = mapper.Map<CommercialAttendanceModel>(commercial),
            CommercialDate = mapper.Map<CommercialDateModel>(commercial),
            CommercialOwnerAndStaff = mapper.Map<CommercialOwnerAndStaffModel>(commercial),
            CommercialPlace = mapper.Map<CommercialPlaceModel>(commercial),
            CommercialParticipantsData = mapper.Map<CommercialParticipantsDataModel>(commercial),
            ServiceAttachmentModel = request.Model.ServiceAttachmentModel,
        };

        #region cron job
        await ApplicationInboxRequestSubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber }
        );
        #endregion

        #region response
        var applicant = await userProfileRepository.GetUserNamesAsync(
            userContext.ProfileId.Value,
            cancellationToken
        );
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        result.FullNameAr = applicant.FullNameAr;
        result.FullNameEn = applicant.FullNameEn;
        return result;
        #endregion
    }

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        Commercial commercial,
        CancellationToken cancellationToken = default
    )
    {
        var isNeedCivilDefenseBeforeLicenseIssued =
            commercial.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                commercial.FKLocationCategoryId.Value,
                cancellationToken
            );
        var isgovenmental =
            await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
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
                nameof(ServiceType.Commercial),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        commercial.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Commercial> CreateCommercialEntityAsync(
        CreateCommercialCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var commercial = new Commercial();
        mapper.Map(request.Model.CommercialAttendance, commercial);
        mapper.Map(request.Model.CommercialOwnerAndStaff, commercial);
        mapper.Map(request.Model.CommercialClassificationAndTitle, commercial);
        mapper.Map(request.Model.CommercialPlace, commercial);
        mapper.Map(request.Model.CommercialDate, commercial);
        mapper.Map(request.Model.CommercialParticipantsData, commercial);
        mapper.Map(request.Model.TermsAndConditionsAgreement, commercial);

        commercial.RequestNumber = ServiceType.Commercial.GenerateRequestNumber();
        commercial.FKLinkedAccountId = linkedAccount.Id;
        commercial.ProcessInstanceId = Guid.NewGuid().ToString();

        #region set event is local or international
        var totalParticipants =
            commercial.InternationalParticipantsCount + commercial.LocalParticipantsCount;
        var totalAttendees =
            commercial.InternationalAttendeesNumber + commercial.LocalAttendeesNumber;
        if (
            commercial.InternationalParticipantsCount >= totalParticipants * 0.10
            || commercial.InternationalAttendeesNumber >= totalAttendees * 0.10
        )
        {
            commercial.IsLocalEvent = false;
        }
        else
        {
            commercial.IsLocalEvent = true;
        }
        #endregion


        await commercialRepository.AddAsync(commercial);
        return commercial;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateCommercialCommand request,
        Commercial Commercial,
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
                Commercial.RequestNumber = request.Model.RequestNumber;
                commercialRepository.Update(Commercial);
            }

            return await UpdateExistingInboxAsync(request, Commercial, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(
            request,
            Commercial,
            linkedAccount,
            cancellationToken
        );
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = Commercial.InternationalAttendeesNumber,
                LocalAttendeesNumber = Commercial.LocalAttendeesNumber,
            },
            cancellationToken
        );

        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateCommercialCommand request,
        Commercial Commercial,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(
            Commercial.FKServiceId,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(
            Commercial.FKCityId,
            cancellationToken
        );
        var location = await applicationRequestSharedService.GetLocationAsync(
            Commercial.FKLocationId,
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

        inbox.ShortName = Commercial.NameEn;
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
        inbox.IssueDateHijri = request.Model.CommercialDate.IssueDateHijri;
        inbox.DueDateHijri = request.Model.CommercialDate.DueDateHijri;
        inbox.IssueDateGregorian = request.Model.CommercialDate.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.CommercialDate.DueDateGregorian;
        inbox.FkCityId = Commercial.FKCityId;
        inbox.FkRegionId = Commercial.FKRegionId;
        inbox.FkLocationId = Commercial.FKLocationId;
        inbox.FkLocationCategoryId = request.Model.CommercialPlace.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateCommercialCommand request,
        Commercial Commercial,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            Commercial.FKServiceId,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(
            Commercial.FKCityId,
            cancellationToken
        );
        var location = await applicationRequestSharedService.GetLocationAsync(
            Commercial.FKLocationId,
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
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Commercial,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = Commercial.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = request.Model.CommercialClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Commercial,
            IssueDateGregorian = request.Model.CommercialDate.IssueDateGregorian,
            DueDateGregorian = request.Model.CommercialDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.CommercialPlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.CommercialPlace.LocationDescription,
            FkCityId = request.Model.CommercialPlace.FKCityId,
            FkLocationId = request.Model.CommercialPlace.FKLocationId,
            FkRegionId = request.Model.CommercialPlace.FKRegionId,
            NameAr = request.Model.CommercialClassificationAndTitle.NameAr,
            NameEn = request.Model.CommercialClassificationAndTitle.NameEn,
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
            FkLocationCategoryId = request.Model.CommercialPlace.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateCommercialCommand request,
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
