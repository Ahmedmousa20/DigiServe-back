using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Summit.Conferences.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Summit.Conference.New.Steps;
using core.Models.Services.Summit.Conferences;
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

namespace services.Modules.services.Summits.Conferences.New.Commands.Create;

public class CreateConferenceHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Conference> conferenceRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ISubLookupRepository subLookupRepository,
    IWorkflowService workflowService,
    IApplicationRequestSharedService applicationRequestSharedService,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IMediator mediator,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateConferenceCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateConferenceCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var conference = await CreateConferenceEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            conference,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        conference.ProcessInstanceId = Guid.NewGuid().ToString();
        if (conference.ConferenceExternalSpeaker is not null)
        {
            foreach (var item in conference.ConferenceExternalSpeaker)
            {
                item.ParentRequestNumber = conference.RequestNumber;
            }
        }
        await StartWorkflowAsync(inbox, conference, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateConferenceModel
        {
            SummitClassificationAndTitle = mapper.Map<ConferenceClassificationAndTitleModel>(conference),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(conference),
            SummitDate = mapper.Map<SummitDateModel>(conference),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(conference),
            SummitPlace = mapper.Map<SummitPlaceModel>(conference),
            ConferenceParticipantsData = mapper.Map<ConferenceParticipantsDataModel>(conference),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(conference),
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
        Conference conference,
        CancellationToken cancellationToken = default
    )
    {
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var isNeedCivilDefenseBeforeLicenseIssued =
            conference.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                conference.FKLocationCategoryId.Value,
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
                nameof(ServiceType.Conference),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        conference.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Conference> CreateConferenceEntityAsync(
        CreateConferenceCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var conference = new Conference();
        mapper.Map(request.Model.SummitAttendance, conference);
        mapper.Map(request.Model.SummitOwnerAndStaff, conference);
        mapper.Map(request.Model.SummitClassificationAndTitle, conference);
        mapper.Map(request.Model.SummitPlace, conference);
        mapper.Map(request.Model.SummitDate, conference);
        mapper.Map(request.Model.SummitSpeakersParticipants, conference);
        mapper.Map(request.Model.ConferenceParticipantsData, conference);
        mapper.Map(request.Model.TermsAndConditionsAgreement, conference);
        mapper.Map(request.Model.SummitSpeakersParticipants, conference);
        conference.AmountOfRentedSpace = request.Model.SummitPlace?.AmountOfRentedSpace;
        conference.RequestNumber = ServiceType.Conference.GenerateRequestNumber();
        if (conference.ConferenceExternalSpeaker is not null)
        {
            foreach (var item in conference.ConferenceExternalSpeaker)
            {
                item.ParentRequestNumber = conference.RequestNumber;
            }
        }
        conference.FKLinkedAccountId = linkedAccount.Id;
        conference.ProcessInstanceId = Guid.NewGuid().ToString();

        conference.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
            request.Model.SummitAttendance.LocalAttendeesNumber.Value,
            request.Model.SummitAttendance.InternationalAttendeesNumber.Value,
            0.15,
            request
                .Model.SummitSpeakersParticipants?.SummitParticipatingCountries?.Select(x => x.FKCountryId)
                .ToHashSet()
                .Count()
                ?? 0,
            (request.Model.SummitSpeakersParticipants?.LocalMaleSpeakersCount ?? 0)
                + (request.Model.SummitSpeakersParticipants?.LocalFemaleSpeakersCount ?? 0),
            (request.Model.SummitSpeakersParticipants?.InternationalMaleSpeakersCount ?? 0)
                + (request.Model.SummitSpeakersParticipants?.InternationalFemaleSpeakersCount ?? 0)
        );
        await conferenceRepository.AddAsync(conference, cancellationToken);
        return conference;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateConferenceCommand request,
        Conference conference,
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
                conference.RequestNumber = request.Model.RequestNumber;
            }

            return await UpdateExistingInboxAsync(request, conference, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, conference, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = conference.InternationalAttendeesNumber,
                LocalAttendeesNumber = conference.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateConferenceCommand request,
        Conference conference,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(conference.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(conference.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            conference.FKLocationId,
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

        inbox.ShortName = conference.NameEn;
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
        inbox.IsLocalEvent = conference.IsLocalEvent;
        inbox.FkCityId = conference.FKCityId;
        inbox.FkRegionId = conference.FKRegionId;
        inbox.FkLocationId = conference.FKLocationId;
        inbox.FkLocationCategoryId = conference.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateConferenceCommand request,
        Conference conference,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(conference.FKServiceId, cancellationToken);
        var city = await subLookupRepository.FindByConditionAsync(x => x.Id == conference.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            conference.FKLocationId,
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
                ServiceType.Conference,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = conference.RequestNumber,
            CityAr = city?.SubLookupAr,
            CityEn = city?.SubLookupEn,
            ShortName = request.Model.SummitClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Conference,
            IssueDateGregorian = request.Model.SummitDate.IssueDateGregorian,
            DueDateGregorian = request.Model.SummitDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.SummitPlace?.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.SummitPlace?.LocationDescription,
            FkCityId = request.Model.SummitPlace?.FKCityId,
            FkLocationId = request.Model.SummitPlace?.FKLocationId,
            FkRegionId = request.Model.SummitPlace?.FKRegionId,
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
            IsLocalEvent = conference.IsLocalEvent,
            FkLocationCategoryId = request.Model.SummitPlace.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateConferenceCommand request,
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
