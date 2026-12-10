using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using core.Models.Services.Summit.AccompanyingCommercial.New.Steps;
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

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Create;

public class CreateAccompanyingAccompanyingCommercialHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<AccompanyingCommercial> AccompanyingCommercialRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    ISubLookupRepository subLookupRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IMediator mediator,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateAccompanyingCommercialCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateAccompanyingCommercialCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var accompanyingCommercial = await CreateAccompanyingCommercialEntityAsync(
            request,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            accompanyingCommercial,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        accompanyingCommercial.ProcessInstanceId = Guid.NewGuid().ToString();
        if (accompanyingCommercial.AccompanyingCommercialExternalSpeakers is not null)
        {
            foreach (var item in accompanyingCommercial.AccompanyingCommercialExternalSpeakers)
            {
                item.ParentRequestNumber = accompanyingCommercial.RequestNumber;
            }
        }
        await StartWorkflowAsync(inbox, accompanyingCommercial, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateAccompanyingCommercialModel
        {
            SummitClassificationAndTitle = mapper.Map<SummitClassificationAndTitleModel>(accompanyingCommercial),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(accompanyingCommercial),
            SummitDate = mapper.Map<SummitDateModel>(accompanyingCommercial),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(accompanyingCommercial),
            SummitPlace = mapper.Map<SummitPlaceModel>(accompanyingCommercial),
            AccompanyingCommercialParticipantsData = mapper.Map<AccompanyingCommercialParticipantsDataModel>(
                accompanyingCommercial
            ),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(accompanyingCommercial),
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
        AccompanyingCommercial AccompanyingCommercial,
        CancellationToken cancellationToken = default
    )
    {
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var isNeedCivilDefenseBeforeLicenseIssued =
            AccompanyingCommercial.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                AccompanyingCommercial.FKLocationCategoryId.Value,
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
                nameof(ServiceType.AccompanyingCommercial),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        AccompanyingCommercial.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<AccompanyingCommercial> CreateAccompanyingCommercialEntityAsync(
        CreateAccompanyingCommercialCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercial = new AccompanyingCommercial();
        mapper.Map(request.Model.SummitAttendance, AccompanyingCommercial);
        mapper.Map(request.Model.SummitOwnerAndStaff, AccompanyingCommercial);
        mapper.Map(request.Model.SummitClassificationAndTitle, AccompanyingCommercial);
        mapper.Map(request.Model.SummitPlace, AccompanyingCommercial);
        mapper.Map(request.Model.SummitDate, AccompanyingCommercial);
        mapper.Map(request.Model.AccompanyingCommercialParticipantsData, AccompanyingCommercial);
        mapper.Map(request.Model.SummitSpeakersParticipants, AccompanyingCommercial);
        mapper.Map(request.Model.TermsAndConditionsAgreement, AccompanyingCommercial);

        AccompanyingCommercial.ProcessInstanceId = Guid.NewGuid().ToString();
        AccompanyingCommercial.RequestNumber = ServiceType.AccompanyingCommercial.GenerateRequestNumber();
        if (AccompanyingCommercial.AccompanyingCommercialExternalSpeakers is not null)
        {
            foreach (var item in AccompanyingCommercial.AccompanyingCommercialExternalSpeakers)
            {
                item.ParentRequestNumber = AccompanyingCommercial.RequestNumber;
            }
        }
        AccompanyingCommercial.FKLinkedAccountId = linkedAccount.Id;
        AccompanyingCommercial.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
            request.Model.AccompanyingCommercialParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.AccompanyingCommercialParticipantsData?.InternationalParticipantsCount ?? 0
        );
        await AccompanyingCommercialRepository.AddAsync(AccompanyingCommercial);
        return AccompanyingCommercial;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateAccompanyingCommercialCommand request,
        AccompanyingCommercial AccompanyingCommercial,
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
                AccompanyingCommercial.RequestNumber = request.Model.RequestNumber;
                AccompanyingCommercialRepository.Update(AccompanyingCommercial);
            }

            return await UpdateExistingInboxAsync(request, AccompanyingCommercial, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, AccompanyingCommercial, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = AccompanyingCommercial.InternationalAttendeesNumber,
                LocalAttendeesNumber = AccompanyingCommercial.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateAccompanyingCommercialCommand request,
        AccompanyingCommercial AccompanyingCommercial,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(
            AccompanyingCommercial.FKServiceId,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(
            AccompanyingCommercial.FKCityId,
            cancellationToken
        );
        var location = await applicationRequestSharedService.GetLocationAsync(
            AccompanyingCommercial.FKLocationId,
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

        inbox.ShortName = AccompanyingCommercial.NameEn;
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
        inbox.IsLocalEvent = AccompanyingCommercial.IsLocalEvent;
        inbox.FkCityId = AccompanyingCommercial.FKCityId;
        inbox.FkRegionId = AccompanyingCommercial.FKRegionId;
        inbox.FkLocationId = AccompanyingCommercial.FKLocationId;
        inbox.FkLocationCategoryId = AccompanyingCommercial.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateAccompanyingCommercialCommand request,
        AccompanyingCommercial AccompanyingCommercial,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            AccompanyingCommercial.FKServiceId,
            cancellationToken
        );

        var city = await subLookupRepository.FindByConditionAsync(
            x => x.Id == AccompanyingCommercial.FKCityId,
            cancellationToken
        );
        var location = await applicationRequestSharedService.GetLocationAsync(
            AccompanyingCommercial.FKLocationId,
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
                ServiceType.AccompanyingCommercial,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = AccompanyingCommercial.RequestNumber,
            CityAr = city?.SubLookupAr,
            CityEn = city?.SubLookupEn,
            ShortName = request.Model.SummitClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.AccompanyingCommercial,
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
            IsLocalEvent = AccompanyingCommercial.IsLocalEvent,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateAccompanyingCommercialCommand request,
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
