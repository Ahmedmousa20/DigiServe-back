using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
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
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Create;
using static core.Enum.Enum;
using AccompanyingConsumptiveModificationEntity = core.Entities.Services.Summit.AccompanyingConsumptives.Modification.AccompanyingConsumptiveModification;

namespace services.Modules.services.Exhbition.AccompanyingConsumptives.Modification.Command.Create;

public class CreateAccompanyingConsumptiveModificationHandler(
    IGenericRepository<AccompanyingConsumptiveModificationEntity> AccompanyingConsumptiveModificationRepository,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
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
)
    : IRequestHandler<
        CreateAccompanyingConsumptiveModificationCommand,
        ApplicationRequestResponseModel
    >
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateAccompanyingConsumptiveModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount =
            await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
                userContext.LinkedAccountId.Value,
                cancellationToken
            );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var AccompanyingConsumptive = (
            await AccompanyingConsumptiveRepository.FindByConditionAsync(c =>
                c.RequestNumber == request.concatedModel.RequestNumber
            )
        ).FirstOrDefault();

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            request.concatedModel.RequestNumber,
            cancellationToken
        );

        // Get the actual tracked entity
        var AccompanyingConsumptiveModification =
            await CreateAccompanyingConsumptiveModificationEntityAsync(
                request,
                AccompanyingConsumptive,
                cancellationToken
            );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            AccompanyingConsumptive,
            AccompanyingConsumptiveModification,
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


        await StartWorkflowAsync(inbox, AccompanyingConsumptiveModification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );
        // Build the return model from the entity (or just Map once)
        var model = mapper.Map<AccompanyingConsumptiveModificationModel>(
            AccompanyingConsumptiveModification
        );

        // If you really need to override/augment parts:
        //  model.SummitDateModel = mapper.Map<SummitDateModel>(AccompanyingConsumptiveModification);
        //model.SummitPlaceModel = mapper.Map<SummitPlaceModel>(AccompanyingConsumptiveModification);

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
        CreateAccompanyingConsumptiveModificationCommand request,
        AccompanyingConsumptiveModificationEntity AccompanyingConsumptiveModification,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.concatedModel.RequestNumber,
            cancellationToken
        );

        inbox.ShortName = AccompanyingConsumptiveModification.NameEn;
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
        CreateAccompanyingConsumptiveModificationCommand request,
        AccompanyingConsumptive AccompanyingConsumptive,
        AccompanyingConsumptiveModificationEntity AccompanyingConsumptiveModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );
        var service = await serviceRepository.GetByIdAsync(
            AccompanyingConsumptiveModification.FKServiceId,
            cancellationToken
        );
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.concatedModel.SummitPlace.FKLocationId,
            cancellationToken
        );

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var inbox = new ApplicationInboxRequest();

        inbox.RequestNumber = AccompanyingConsumptiveModification.RequestNumber;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.AccompanyingConsumptive,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );

        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.ParentRequestNumber = AccompanyingConsumptive.RequestNumber;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.Modification;
        inbox.FKServiceId = (int)request.concatedModel.FKServiceId!;
        inbox.ShortName = AccompanyingConsumptive.ShortName;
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
        inbox.FkLocationCategoryId = request.concatedModel.SummitPlace.FKLocationCategoryId;
        inbox.FkLocationId = request.concatedModel.SummitPlace.FKLocationId;
        inbox.NameEn = AccompanyingConsumptive.NameEn;
        inbox.NameAr = AccompanyingConsumptive.NameAr;

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateAccompanyingConsumptiveModificationCommand request,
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
        CreateAccompanyingConsumptiveModificationCommand request,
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

    private async Task<AccompanyingConsumptiveModificationEntity> CreateAccompanyingConsumptiveModificationEntityAsync(
        CreateAccompanyingConsumptiveModificationCommand request,
        AccompanyingConsumptive AccompanyingConsumptive,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingConsumptiveModification = new AccompanyingConsumptiveModificationEntity
        {
            RequestNumber = ServiceType.AccompanyingConsumptive.GenerateRequestNumber(),
            FKAccompanyingConsumptiveId = AccompanyingConsumptive.Id,
            FKLinkedAccountId = userContext.LinkedAccountId!.Value,
        };

        mapper.Map(AccompanyingConsumptive, AccompanyingConsumptiveModification);
        mapper.Map(request.concatedModel.Declaration, AccompanyingConsumptiveModification);
        mapper.Map(request.concatedModel.SummitDate, AccompanyingConsumptiveModification);
        mapper.Map(request.concatedModel.SummitPlace, AccompanyingConsumptiveModification);
        mapper.Map(request.concatedModel.SummitModifyToggle, AccompanyingConsumptiveModification);
        mapper.Map(request.concatedModel.SummitModifyReason, AccompanyingConsumptiveModification);

        AccompanyingConsumptiveModification.RequestNumber =
            ServiceType.AccompanyingConsumptive.GenerateRequestNumber();
        AccompanyingConsumptiveModification.Id = 0;

        await AccompanyingConsumptiveModificationRepository.AddAsync(
            AccompanyingConsumptiveModification
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return the tracked entity
        return AccompanyingConsumptiveModification;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateAccompanyingConsumptiveModificationCommand request,
        AccompanyingConsumptive AccompanyingConsumptive,
        AccompanyingConsumptiveModificationEntity AccompanyingConsumptiveModification,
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
                AccompanyingConsumptiveModification.RequestNumber = request
                    .concatedModel
                    .RequestNumber;
                AccompanyingConsumptiveModificationRepository.Update(
                    AccompanyingConsumptiveModification
                );
            }

            return await UpdateExistingInboxAsync(
                request,
                AccompanyingConsumptiveModification,
                cancellationToken
            );
        }
        // FKServiceId = request.concatedModel.AccompanyingConsumptiveModificationModel.FKServiceId;
        var inbox = await CreateNewInboxAsync(
            request,
            AccompanyingConsumptive,
            AccompanyingConsumptiveModification,
            linkedAccount,
            cancellationToken
        );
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

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        AccompanyingConsumptiveModification accompanyingConsumptiveModification,
        CancellationToken cancellationToken = default
    )
    {
        var isNeedCivilDefenseBeforeLicenseIssued =
            accompanyingConsumptiveModification.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                accompanyingConsumptiveModification.FKLocationCategoryId.Value,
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
                nameof(ServiceType.AccompanyingConsumptive),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                accompanyingConsumptiveModification.IsDateChanged,
                accompanyingConsumptiveModification.IsPlaceChanged,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
    }
}
