using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Summit.Forum.New.Steps;
using core.Models.Services.Summit.Forums;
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
using forumModel = core.Entities.Services.Summit.Forums.New.Forum;

namespace services.Modules.services.Summits.Forums.New.Commands.Create;

public class CreateForumeHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<forumModel> forumRepository,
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
) : IRequestHandler<CreateForumCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateForumCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Forum = await CreateForumEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Forum,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        Forum.ProcessInstanceId = Guid.NewGuid().ToString();
        if (Forum.ForumExternalSpeaker is not null)
        {
            foreach (var item in Forum.ForumExternalSpeaker)
            {
                item.ParentRequestNumber = Forum.RequestNumber;
            }
        }
        await StartWorkflowAsync(inbox, Forum, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateForumModel
        {
            SummitClassificationAndTitle = mapper.Map<ForumClassificationAndTitleModel>(Forum),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(Forum),
            SummitDate = mapper.Map<SummitDateModel>(Forum),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(Forum),
            SummitPlace = mapper.Map<SummitPlaceModel>(Forum),
            ForumParticipantsData = mapper.Map<ForumParticipantsDataModel>(Forum),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(Forum),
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
        forumModel forum,
        CancellationToken cancellationToken = default
    )
    {
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var isNeedCivilDefenseBeforeLicenseIssued =
            forum.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                forum.FKLocationCategoryId.Value,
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
                nameof(ServiceType.Forum),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        forum.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<forumModel> CreateForumEntityAsync(
        CreateForumCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var forum = new forumModel();
        mapper.Map(request.Model.SummitAttendance, forum);
        mapper.Map(request.Model.SummitOwnerAndStaff, forum);
        mapper.Map(request.Model.SummitClassificationAndTitle, forum);
        mapper.Map(request.Model.SummitPlace, forum);
        mapper.Map(request.Model.SummitDate, forum);
        mapper.Map(request.Model.ForumParticipantsData, forum);
        mapper.Map(request.Model.SummitSpeakersParticipants, forum);
        mapper.Map(request.Model.TermsAndConditionsAgreement, forum);

        forum.ProcessInstanceId = Guid.NewGuid().ToString();
        forum.AmountOfRentedSpace = request.Model.SummitPlace?.AmountOfRentedSpace;
        forum.RequestNumber = ServiceType.Forum.GenerateRequestNumber();
        if (forum.ForumExternalSpeaker is not null)
        {
            foreach (var item in forum.ForumExternalSpeaker)
            {
                item.ParentRequestNumber = forum.RequestNumber;
            }
        }
        forum.FKLinkedAccountId = linkedAccount.Id;
        forum.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
            request.Model.ForumParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.ForumParticipantsData?.InternationalParticipantsCount ?? 0
        );
        await forumRepository.AddAsync(forum, cancellationToken);
        return forum;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateForumCommand request,
        forumModel forum,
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
                forum.RequestNumber = request.Model.RequestNumber;
                forumRepository.Update(forum);
            }

            return await UpdateExistingInboxAsync(request, forum, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, forum, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = forum.InternationalAttendeesNumber,
                LocalAttendeesNumber = forum.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateForumCommand request,
        forumModel forum,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(forum.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(forum.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(forum.FKLocationId, cancellationToken);
        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        inbox.ShortName = forum.NameEn;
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
        inbox.IsLocalEvent = forum.IsLocalEvent;
        inbox.FkCityId = forum.FKCityId;
        inbox.FkRegionId = forum.FKRegionId;
        inbox.FkLocationId = forum.FKLocationId;
        inbox.FkLocationCategoryId = forum.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateForumCommand request,
        forumModel forum,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(forum.FKServiceId, cancellationToken);
        var city = await subLookupRepository.FindByConditionAsync(x => x.Id == forum.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(forum.FKLocationId, cancellationToken);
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
                ServiceType.Forum,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = forum.RequestNumber,
            CityAr = city?.SubLookupAr,
            CityEn = city?.SubLookupEn,
            ShortName = request.Model.SummitClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Forum,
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
            IsLocalEvent = forum.IsLocalEvent,
            FkLocationCategoryId = forum.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateForumCommand request,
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
