using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.AccompanyingConsumptive.New.Steps;
using core.Models.Services.Summit.AccompanyingConsumptives;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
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
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.Create;

public class CreateAccompanyingConsumptiveHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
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
    ISubLookupRepository subLookupRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IMediator mediator,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateAccompanyingConsumptiveCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateAccompanyingConsumptiveCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var accompanyingConsumptive = await CreateAccompanyingConsumptiveEntityAsync(
            request,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            accompanyingConsumptive,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        accompanyingConsumptive.ProcessInstanceId = Guid.NewGuid().ToString();
        if (accompanyingConsumptive.AccompanyingConsumptiveExternalSpeakers is not null)
        {
            foreach (var item in accompanyingConsumptive.AccompanyingConsumptiveExternalSpeakers)
            {
                item.ParentRequestNumber = accompanyingConsumptive.RequestNumber;
            }
        }
        await StartWorkflowAsync(inbox, accompanyingConsumptive, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateAccompanyingConsumptiveModel
        {
            SummitClassificationAndTitle = mapper.Map<SummitClassificationAndTitleModel>(accompanyingConsumptive),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(accompanyingConsumptive),
            SummitDate = mapper.Map<SummitDateModel>(accompanyingConsumptive),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(accompanyingConsumptive),
            SummitPlace = mapper.Map<SummitPlaceModel>(accompanyingConsumptive),
            AccompanyingConsumptiveParticipantsData = mapper.Map<AccompanyingConsumptiveParticipantsDataModel>(
                accompanyingConsumptive
            ),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(accompanyingConsumptive),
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
        AccompanyingConsumptive accompanyingConsumptive,
        CancellationToken cancellationToken = default
    )
    {
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var isNeedCivilDefenseBeforeLicenseIssued =
            accompanyingConsumptive.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                accompanyingConsumptive.FKLocationCategoryId.Value,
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
                nameof(ServiceType.AccompanyingConsumptive),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        accompanyingConsumptive.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<AccompanyingConsumptive> CreateAccompanyingConsumptiveEntityAsync(
        CreateAccompanyingConsumptiveCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingConsumptive = new AccompanyingConsumptive();
        mapper.Map(request.Model.SummitAttendance, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitOwnerAndStaff, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitClassificationAndTitle, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitPlace, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitDate, AccompanyingConsumptive);
        mapper.Map(request.Model.AccompanyingConsumptiveParticipantsData, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitSpeakersParticipants, AccompanyingConsumptive);
        mapper.Map(request.Model.TermsAndConditionsAgreement, AccompanyingConsumptive);

        AccompanyingConsumptive.ProcessInstanceId = Guid.NewGuid().ToString();
        AccompanyingConsumptive.RequestNumber = ServiceType.AccompanyingConsumptive.GenerateRequestNumber();
        if (AccompanyingConsumptive.AccompanyingConsumptiveExternalSpeakers is not null)
        {
            foreach (var item in AccompanyingConsumptive.AccompanyingConsumptiveExternalSpeakers)
            {
                item.ParentRequestNumber = AccompanyingConsumptive.RequestNumber;
            }
        }
        AccompanyingConsumptive.FKLinkedAccountId = linkedAccount.Id;
        AccompanyingConsumptive.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
            request.Model.SummitAttendance.LocalAttendeesNumber.Value,
            request.Model.SummitAttendance.InternationalAttendeesNumber.Value,
            0.15,
            request
                .Model.SummitSpeakersParticipants?.SummitParticipatingCountries?.Select(x => x.FKCountryId)
                .ToHashSet()
                .Count() ?? 0,
            (request.Model.SummitSpeakersParticipants?.LocalMaleSpeakersCount ?? 0)
                + (request.Model.SummitSpeakersParticipants?.LocalFemaleSpeakersCount ?? 0),
            (request.Model.SummitSpeakersParticipants?.InternationalMaleSpeakersCount ?? 0)
                + (request.Model.SummitSpeakersParticipants?.InternationalFemaleSpeakersCount ?? 0),
            request.Model.AccompanyingConsumptiveParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.AccompanyingConsumptiveParticipantsData?.InternationalParticipantsCount ?? 0
        );
        await AccompanyingConsumptiveRepository.AddAsync(AccompanyingConsumptive);
        return AccompanyingConsumptive;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateAccompanyingConsumptiveCommand request,
        AccompanyingConsumptive AccompanyingConsumptive,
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
                AccompanyingConsumptive.RequestNumber = request.Model.RequestNumber;
                AccompanyingConsumptiveRepository.Update(AccompanyingConsumptive);
            }

            return await UpdateExistingInboxAsync(request, AccompanyingConsumptive, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, AccompanyingConsumptive, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = AccompanyingConsumptive.InternationalAttendeesNumber,
                LocalAttendeesNumber = AccompanyingConsumptive.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateAccompanyingConsumptiveCommand request,
        AccompanyingConsumptive AccompanyingConsumptive,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(
            AccompanyingConsumptive.FKServiceId,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(
            AccompanyingConsumptive.FKCityId,
            cancellationToken
        );
        var location = await applicationRequestSharedService.GetLocationAsync(
            AccompanyingConsumptive.FKLocationId,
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

        inbox.ShortName = AccompanyingConsumptive.NameEn;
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
        inbox.IssueDateHijri = request.Model.SummitDate.IssueDateHijri;
        inbox.DueDateHijri = request.Model.SummitDate.DueDateHijri;
        inbox.IssueDateGregorian = request.Model.SummitDate.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.SummitDate.DueDateGregorian;
        inbox.IsLocalEvent = AccompanyingConsumptive.IsLocalEvent;
        inbox.FkCityId = AccompanyingConsumptive.FKCityId;
        inbox.FkRegionId = AccompanyingConsumptive.FKRegionId;
        inbox.FkLocationId = AccompanyingConsumptive.FKLocationId;
        inbox.FkLocationCategoryId = AccompanyingConsumptive.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateAccompanyingConsumptiveCommand request,
        AccompanyingConsumptive AccompanyingConsumptive,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            AccompanyingConsumptive.FKServiceId,
            cancellationToken
        );
        var city = await subLookupRepository.FindByConditionAsync(
            x => x.Id == AccompanyingConsumptive.FKCityId,
            cancellationToken
        );
        var location = await applicationRequestSharedService.GetLocationAsync(
            AccompanyingConsumptive.FKLocationId,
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
                ServiceType.AccompanyingConsumptive,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = AccompanyingConsumptive.RequestNumber,
            CityAr = city?.SubLookupAr,
            CityEn = city?.SubLookupEn,
            ShortName = request.Model.SummitClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.AccompanyingConsumptive,
            IssueDateGregorian = request.Model.SummitDate.IssueDateGregorian,
            DueDateGregorian = request.Model.SummitDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.SummitPlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.SummitPlace.LocationDescription,
            FkCityId = request.Model.SummitPlace.FKCityId,
            FkLocationId = request.Model.SummitPlace.FKLocationId,
            FkRegionId = request.Model.SummitPlace.FKRegionId,
            NameAr = request.Model.SummitClassificationAndTitle.NameAr,
            NameEn = request.Model.SummitClassificationAndTitle.NameEn,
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
            IsLocalEvent = AccompanyingConsumptive.IsLocalEvent,
            FkLocationCategoryId = AccompanyingConsumptive.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateAccompanyingConsumptiveCommand request,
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
