using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Summit.Seminars.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.Seminars;
using core.Models.Services.Summit.Seminars.New.Steps;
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

namespace services.Modules.services.Summits.Seminars.New.Commands.Create;

public class CreateAccompanyingSeminarHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Seminar> SeminarRepository,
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
) : IRequestHandler<CreateSeminarCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateSeminarCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Seminar = await CreateSeminarEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Seminar,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        Seminar.ProcessInstanceId = Guid.NewGuid().ToString();
        if (Seminar.SeminarExternalSpeakers is not null)
        {
            foreach (var item in Seminar.SeminarExternalSpeakers)
            {
                item.ParentRequestNumber = Seminar.RequestNumber;
            }
        }
        await StartWorkflowAsync(inbox, Seminar, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        await transaction.CommitAsync(cancellationToken);

        var model = new CreateSeminarModel
        {
            SummitClassificationAndTitle = mapper.Map<SummitClassificationAndTitleModel>(Seminar),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(Seminar),
            SummitDate = mapper.Map<SummitDateModel>(Seminar),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(Seminar),
            SummitPlace = mapper.Map<SummitPlaceModel>(Seminar),
            SeminarParticipantsData = mapper.Map<SeminarParticipantsDataModel>(Seminar),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(Seminar),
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
        Seminar seminar,
        CancellationToken cancellationToken = default
    )
    {
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var isNeedCivilDefenseBeforeLicenseIssued =
            seminar.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                seminar.FKLocationCategoryId.Value,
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
                nameof(ServiceType.Seminar),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        seminar.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Seminar> CreateSeminarEntityAsync(
        CreateSeminarCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var Seminar = new Seminar();
        mapper.Map(request.Model.SummitAttendance, Seminar);
        mapper.Map(request.Model.SummitOwnerAndStaff, Seminar);
        mapper.Map(request.Model.SummitClassificationAndTitle, Seminar);
        mapper.Map(request.Model.SummitPlace, Seminar);
        mapper.Map(request.Model.SummitDate, Seminar);
        mapper.Map(request.Model.SeminarParticipantsData, Seminar);
        mapper.Map(request.Model.SummitSpeakersParticipants, Seminar);
        mapper.Map(request.Model.TermsAndConditionsAgreement, Seminar);

        Seminar.ProcessInstanceId = Guid.NewGuid().ToString();
        Seminar.RequestNumber = ServiceType.Seminar.GenerateRequestNumber();
        if (Seminar.SeminarExternalSpeakers is not null)
        {
            foreach (var item in Seminar.SeminarExternalSpeakers)
            {
                item.ParentRequestNumber = Seminar.RequestNumber;
            }
        }
        Seminar.FKLinkedAccountId = linkedAccount.Id;
        Seminar.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
                + (request.Model.SummitSpeakersParticipants?.InternationalFemaleSpeakersCount ?? 0)
        );
        await SeminarRepository.AddAsync(Seminar);
        return Seminar;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateSeminarCommand request,
        Seminar Seminar,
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
                Seminar.RequestNumber = request.Model.RequestNumber;
                SeminarRepository.Update(Seminar);
            }

            return await UpdateExistingInboxAsync(request, Seminar, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, Seminar, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = Seminar.InternationalAttendeesNumber,
                LocalAttendeesNumber = Seminar.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateSeminarCommand request,
        Seminar Seminar,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(Seminar.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(Seminar.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(Seminar.FKLocationId, cancellationToken);
        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        inbox.ShortName = Seminar.NameEn;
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
        inbox.IsLocalEvent = Seminar.IsLocalEvent;
        inbox.FkCityId = Seminar.FKCityId;
        inbox.FkRegionId = Seminar.FKRegionId;
        inbox.FkLocationId = Seminar.FKLocationId;
        inbox.FkLocationCategoryId = Seminar.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateSeminarCommand request,
        Seminar Seminar,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(Seminar.FKServiceId, cancellationToken);
        var city = await subLookupRepository.FindByConditionAsync(x => x.Id == Seminar.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(Seminar.FKLocationId, cancellationToken);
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
                ServiceType.Seminar,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = Seminar.RequestNumber,
            CityAr = city?.SubLookupAr,
            CityEn = city?.SubLookupEn,
            ShortName = request.Model.SummitClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Seminar,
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
            IsLocalEvent = Seminar.IsLocalEvent,
            FkLocationCategoryId = request.Model.SummitPlace.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateSeminarCommand request,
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
