using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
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
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Create;
using static core.Enum.Enum;
using AccompanyingCommercialModificationEntity = core.Entities.Services.Summit.AccompanyingCommercials.Modification.AccompanyingCommercialModification;

namespace services.Modules.services.Exhbition.AccompanyingCommercials.Modification.Command.Create;

public class CreateAccompanyingCommercialModificationHandler(
    IGenericRepository<AccompanyingCommercialModificationEntity> AccompanyingCommercialModificationRepository,
    IGenericRepository<AccompanyingCommercial> AccompanyingCommercialRepository,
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
) : IRequestHandler<CreateAccompanyingCommercialModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateAccompanyingCommercialModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var AccompanyingCommercial = (
            await AccompanyingCommercialRepository.FindByConditionAsync(c =>
                c.RequestNumber == request.concatedModel.RequestNumber
            )
        ).FirstOrDefault();

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            request.concatedModel.RequestNumber,
            cancellationToken
        );

        // Get the actual tracked entity
        var AccompanyingCommercialModification = await CreateAccompanyingCommercialModificationEntityAsync(
            request,
            AccompanyingCommercial,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            AccompanyingCommercial,
            AccompanyingCommercialModification,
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

        await StartWorkflowAsync(inbox, AccompanyingCommercialModification, cancellationToken);
        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );
        // Build the return model from the entity (or just Map once)
        var model = mapper.Map<AccompanyingCommercialModificationModel>(AccompanyingCommercialModification);

        // If you really need to override/augment parts:
        //  model.SummitDateModel = mapper.Map<SummitDateModel>(AccompanyingCommercialModification);
        //model.SummitPlaceModel = mapper.Map<SummitPlaceModel>(AccompanyingCommercialModification);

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

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateAccompanyingCommercialModificationCommand request,
        AccompanyingCommercialModificationEntity AccompanyingCommercialModification,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.concatedModel.RequestNumber,
            cancellationToken
        );

        inbox.ShortName = AccompanyingCommercialModification.NameEn;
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
        CreateAccompanyingCommercialModificationCommand request,
        AccompanyingCommercial AccompanyingCommercial,
        AccompanyingCommercialModificationEntity AccompanyingCommercialModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );
        var service = await serviceRepository.GetByIdAsync(
            AccompanyingCommercialModification.FKServiceId,
            cancellationToken
        );
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.concatedModel.SummitPlace.FKLocationId,
            cancellationToken
        );

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var inbox = new ApplicationInboxRequest();

        inbox.RequestNumber = AccompanyingCommercialModification.RequestNumber;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.AccompanyingCommercial,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.ParentRequestNumber = AccompanyingCommercial.RequestNumber;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.Modification;
        inbox.FKServiceId = (int)request.concatedModel.FKServiceId!;
        inbox.ShortName = AccompanyingCommercial.ShortName;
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
        inbox.NameEn = AccompanyingCommercial.NameEn;
        inbox.NameAr = AccompanyingCommercial.NameAr;

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateAccompanyingCommercialModificationCommand request,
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
        CreateAccompanyingCommercialModificationCommand request,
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

    private async Task<AccompanyingCommercialModificationEntity> CreateAccompanyingCommercialModificationEntityAsync(
        CreateAccompanyingCommercialModificationCommand request,
        AccompanyingCommercial AccompanyingCommercial,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercialModification = new AccompanyingCommercialModificationEntity
        {
            RequestNumber = ServiceType.AccompanyingCommercial.GenerateRequestNumber(),
            FKAccompanyingCommercialId = AccompanyingCommercial.Id,
            FKLinkedAccountId = userContext.LinkedAccountId!.Value,
        };

        mapper.Map(AccompanyingCommercial, AccompanyingCommercialModification);
        mapper.Map(request.concatedModel.Declaration, AccompanyingCommercialModification);
        mapper.Map(request.concatedModel.SummitDate, AccompanyingCommercialModification);
        mapper.Map(request.concatedModel.SummitPlace, AccompanyingCommercialModification);
        mapper.Map(request.concatedModel.SummitModifyToggle, AccompanyingCommercialModification);
        mapper.Map(request.concatedModel.SummitModifyReason, AccompanyingCommercialModification);

        AccompanyingCommercialModification.RequestNumber = ServiceType.AccompanyingCommercial.GenerateRequestNumber();
        AccompanyingCommercialModification.Id = 0;

        await AccompanyingCommercialModificationRepository.AddAsync(AccompanyingCommercialModification);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return the tracked entity
        return AccompanyingCommercialModification;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateAccompanyingCommercialModificationCommand request,
        AccompanyingCommercial AccompanyingCommercial,
        AccompanyingCommercialModificationEntity AccompanyingCommercialModification,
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
                AccompanyingCommercialModification.RequestNumber = request.concatedModel.RequestNumber;
                AccompanyingCommercialModificationRepository.Update(AccompanyingCommercialModification);
            }

            return await UpdateExistingInboxAsync(request, AccompanyingCommercialModification, cancellationToken);
        }
        // FKServiceId = request.concatedModel.AccompanyingCommercialModificationModel.FKServiceId;
        var inbox = await CreateNewInboxAsync(
            request,
            AccompanyingCommercial,
            AccompanyingCommercialModification,
            linkedAccount,
            cancellationToken
        );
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

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        AccompanyingCommercialModification accompanyingCommercialModification,
        CancellationToken cancellationToken = default
    )
    {
        var isNeedCivilDefenseBeforeLicenseIssued =
            accompanyingCommercialModification.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                accompanyingCommercialModification.FKLocationCategoryId.Value,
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
                nameof(ServiceType.AccompanyingCommercial),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                accompanyingCommercialModification.IsDateChanged,
                accompanyingCommercialModification.IsPlaceChanged,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
