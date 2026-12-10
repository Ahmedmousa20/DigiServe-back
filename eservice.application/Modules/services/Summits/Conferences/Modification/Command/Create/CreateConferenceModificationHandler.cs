using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Summit.Conferences.Modification;
using core.Entities.Services.Summit.Conferences.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Summit.Conferences.Modification;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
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
using services.Modules.services.ServicesCalenders.Shared;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;
using ConferenceModificationEntity = core.Entities.Services.Summit.Conferences.Modification.ConferenceModification;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Create;

public class CreateConferenceModificationHandler(
    IGenericRepository<ConferenceModificationEntity> conferenceModificationRepository,
    IGenericRepository<Conference> conferenceRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IMapper mapper,
    IStatusRepository statusRepository,
    IServiceRepository serviceRepository,
    IWorkflowService workflowService,
    IGenericRepository<EnumValue> enumRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IServicesCalenderModificationService servicesCalenderModificationService,
    IApplicationRequestSharedService applicationRequestSharedService,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateConferenceModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount =
            await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
                userContext.LinkedAccountId.Value,
                cancellationToken
            );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Conference = (
            await conferenceRepository.FindByConditionAsync(c =>
                c.RequestNumber == request.concatedModel.RequestNumber
            )
        ).FirstOrDefault();

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            request.concatedModel.RequestNumber,
            cancellationToken
        );

        // Get the actual tracked entity
        var ConferenceModification = await CreateConferenceModificationEntityAsync(
            request,
            Conference,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Conference,
            ConferenceModification,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        // The portal calendar is switched off for modification requests.
        // Stored before the workflow starts: a modification issued its license directly is approved right away,
        // and the approval copies these documents onto the main request.
        // await servicesCalenderModificationService.SaveModificationDocsAsync(
        //     inbox,
        //     request.concatedModel.Declaration?.AddedToElectronicPortalCalendar,
        //     request.concatedModel.Declaration?.CalenderDocs,
        //     cancellationToken
        // );
        #endregion


        await StartWorkflowAsync(inbox, ConferenceModification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );
        // Build the return model from the entity (or just Map once)
        var model = mapper.Map<ConferenceModificationModel>(ConferenceModification);

        // If you really need to override/augment parts:
        //  model.ConferenceDateModel = mapper.Map<ConferenceDateModel>(ConferenceModification);
        //model.ConferencePlaceModel = mapper.Map<ConferencePlaceModel>(ConferenceModification);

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

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateConferenceModificationCommand request,
        ConferenceModificationEntity conferenceModification,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.concatedModel.RequestNumber,
            cancellationToken
        );

        inbox.ShortName = conferenceModification.NameEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.concatedModel.SummitPlace.FKLocationId,
            cancellationToken
        );
        inbox.FkLocationCategoryId = request.concatedModel.SummitPlace.FKLocationCategoryId;
        inbox.FkLocationId = location?.Id ?? request.concatedModel.SummitPlace.FKLocationId;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateConferenceModificationCommand request,
        Conference conference,
        ConferenceModificationEntity conferenceModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );
        var service = await serviceRepository.GetByIdAsync(
            conferenceModification.FKServiceId,
            cancellationToken
        );
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.concatedModel.SummitPlace.FKLocationId,
            cancellationToken
        );

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var inbox = new ApplicationInboxRequest();

        inbox.RequestNumber = conferenceModification.RequestNumber;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.Conference,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );

        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.ParentRequestNumber = conference.RequestNumber;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.Modification;
        inbox.FKServiceId = (int)request.concatedModel.FKServiceId!;
        inbox.ShortName = conference.ShortName;
        inbox.ServiceNameAr = service.NameAr!;
        inbox.ServiceNameEn = service.Name!;
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkCompanyId = userContext.CompanyId!.Value;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;
        inbox.FkLocationId = request.concatedModel.SummitPlace.FKLocationId;
        inbox.NameEn = conference.NameEn;
        inbox.NameAr = conference.NameAr;
        inbox.FkLocationCategoryId = request.concatedModel.SummitPlace.FKLocationCategoryId;

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.concatedModel.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.concatedModel.RequestNumber,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(
        CreateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.concatedModel.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<ConferenceModificationEntity> CreateConferenceModificationEntityAsync(
        CreateConferenceModificationCommand request,
        Conference conference,
        CancellationToken cancellationToken
    )
    {
        var conferenceModification = new ConferenceModificationEntity
        {
            RequestNumber = ServiceType.Conference.GenerateRequestNumber(),
            FKConferenceId = conference.Id,
            FKLinkedAccountId = userContext.LinkedAccountId!.Value,
        };

        mapper.Map(conference, conferenceModification);
        mapper.Map(request.concatedModel.Declaration, conferenceModification);
        mapper.Map(request.concatedModel.SummitDate, conferenceModification);
        mapper.Map(request.concatedModel.SummitPlace, conferenceModification);
        mapper.Map(request.concatedModel.SummitModifyToggle, conferenceModification);
        mapper.Map(request.concatedModel.SummitModifyReason, conferenceModification);

        conferenceModification.RequestNumber = ServiceType.Conference.GenerateRequestNumber();
        conferenceModification.Id = 0;

        await conferenceModificationRepository.AddAsync(conferenceModification);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return the tracked entity
        return conferenceModification;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateConferenceModificationCommand request,
        Conference conference,
        ConferenceModificationEntity conferenceModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (
            await IsExistingRequestAsync(request, cancellationToken)
            && request.concatedModel.IsModificationRequestNumber == true
        )
        {
            await RemoveDraftAsync(request, cancellationToken);
            if (request.concatedModel.RequestNumber is not null)
            {
                conferenceModification.RequestNumber = request.concatedModel.RequestNumber;
                conferenceModificationRepository.Update(conferenceModification);
            }

            return await UpdateExistingInboxAsync(
                request,
                conferenceModification,
                cancellationToken
            );
        }
        // FKServiceId = request.concatedModel.ConferenceModificationModel.FKServiceId;
        var inbox = await CreateNewInboxAsync(
            request,
            conference,
            conferenceModification,
            linkedAccount,
            cancellationToken
        );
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

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        ConferenceModification conferenceModification,
        CancellationToken cancellationToken = default
    )
    {
        var isNeedCivilDefenseBeforeLicenseIssued =
            conferenceModification.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                conferenceModification.FKLocationCategoryId.Value,
                cancellationToken
            );
        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                _isGovernmentalAccount,
                nameof(ServiceType.Conference),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                conferenceModification.IsDateChanged,
                conferenceModification.IsPlaceChanged,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
    }
}
