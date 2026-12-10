using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Exhibition.Consumptives.Modification;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.Modification;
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
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;
using ConsumptiveModificationEntity = core.Entities.Services.Exhibition.Consumptives.Modification.ConsumptiveModification;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Create;

public class CreateConsumptiveModificationHandler(
    IGenericRepository<ConsumptiveModificationEntity> ConsumptiveModificationRepository,
    IGenericRepository<Consumptive> ConsumptiveRepository,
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
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateConsumptiveModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateConsumptiveModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Consumptive = (
            await ConsumptiveRepository.FindByConditionAsync(c =>
                c.RequestNumber == request.concatedModel.RequestNumber
            )
        ).FirstOrDefault();

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            request.concatedModel.RequestNumber,
            cancellationToken
        );

        // Get the actual tracked entity
        var ConsumptiveModification = await CreateConsumptiveModificationEntityAsync(
            request,
            Consumptive,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Consumptive,
            ConsumptiveModification,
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

        await StartWorkflowAsync(inbox, ConsumptiveModification, cancellationToken);
        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );
        // Build the return model from the entity (or just Map once)
        var model = mapper.Map<ConsumptiveModificationModel>(ConsumptiveModification);

        // If you really need to override/augment parts:
        //  model.ConsumptiveDateModel = mapper.Map<ConsumptiveDateModel>(ConsumptiveModification);
        //model.ConsumptivePlaceModel = mapper.Map<ConsumptivePlaceModel>(ConsumptiveModification);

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
        CreateConsumptiveModificationCommand request,
        ConsumptiveModificationEntity ConsumptiveModification,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.concatedModel.RequestNumber,
            cancellationToken
        );

        inbox.ShortName = ConsumptiveModification.NameEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
        inbox.FkLocationCategoryId = request.concatedModel.ConsumptivePlace.FKLocationCategoryId;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateConsumptiveModificationCommand request,
        Consumptive Consumptive,
        ConsumptiveModificationEntity ConsumptiveModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );
        var service = await serviceRepository.GetByIdAsync(ConsumptiveModification.FKServiceId, cancellationToken);
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.concatedModel.ConsumptivePlace.FKLocationId,
            cancellationToken
        );

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var inbox = new ApplicationInboxRequest();

        inbox.RequestNumber = ConsumptiveModification.RequestNumber;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.Consumptive,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );

        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.ParentRequestNumber = Consumptive.RequestNumber;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.Modification;
        inbox.FKServiceId = (int)request.concatedModel.FKServiceId!;
        inbox.ShortName = Consumptive.ShortName;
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
        inbox.FkLocationCategoryId = request.concatedModel.ConsumptivePlace.FKLocationCategoryId;
        inbox.FkLocationId = request.concatedModel.ConsumptivePlace.FKLocationId;
        inbox.NameEn = Consumptive.NameEn;
        inbox.NameAr = Consumptive.NameAr;

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateConsumptiveModificationCommand request,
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
        CreateConsumptiveModificationCommand request,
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

    private async Task<ConsumptiveModificationEntity> CreateConsumptiveModificationEntityAsync(
        CreateConsumptiveModificationCommand request,
        Consumptive Consumptive,
        CancellationToken cancellationToken
    )
    {
        var ConsumptiveModification = new ConsumptiveModificationEntity
        {
            RequestNumber = ServiceType.Consumptive.GenerateRequestNumber(),
            FKConsumptiveId = Consumptive.Id,
            FKLinkedAccountId = userContext.LinkedAccountId!.Value,
        };

        mapper.Map(Consumptive, ConsumptiveModification);
        mapper.Map(request.concatedModel.Declaration, ConsumptiveModification);
        mapper.Map(request.concatedModel.ConsumptiveDate, ConsumptiveModification);
        mapper.Map(request.concatedModel.ConsumptivePlace, ConsumptiveModification);
        mapper.Map(request.concatedModel.ConsumptiveModifyToggle, ConsumptiveModification);
        mapper.Map(request.concatedModel.ConsumptiveModifyReason, ConsumptiveModification);

        ConsumptiveModification.RequestNumber = ServiceType.Consumptive.GenerateRequestNumber();
        ConsumptiveModification.Id = 0;

        ConsumptiveModification.ConsumptiveDates.ToList().ForEach(h => h.Id = 0);
        await ConsumptiveModificationRepository.AddAsync(ConsumptiveModification);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return the tracked entity
        return ConsumptiveModification;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateConsumptiveModificationCommand request,
        Consumptive Consumptive,
        ConsumptiveModificationEntity ConsumptiveModification,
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
                ConsumptiveModification.RequestNumber = request.concatedModel.RequestNumber;
                ConsumptiveModificationRepository.Update(ConsumptiveModification);
            }

            return await UpdateExistingInboxAsync(request, ConsumptiveModification, cancellationToken);
        }
        // FKServiceId = request.concatedModel.ConsumptiveModificationModel.FKServiceId;
        var inbox = await CreateNewInboxAsync(
            request,
            Consumptive,
            ConsumptiveModification,
            linkedAccount,
            cancellationToken
        );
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

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        ConsumptiveModification consumptiveModification,
        CancellationToken cancellationToken = default
    )
    {
        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                _isGovernmentalAccount,
                nameof(ServiceType.Consumptive),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                consumptiveModification.IsEventHeldOnSeparateDays.HasValue
                    && consumptiveModification.IsEventHeldOnSeparateDays.Value,
                consumptiveModification.IsDateChanged,
                consumptiveModification.IsPlaceChanged
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
