using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Extensions;
using core.Models.EditServices.Exhibition.EditedInformative;
using core.Models.Services;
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
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;
using InformativeModificationEntity = core.Entities.Services.Exhibition.Informatives.Modification.InformativeModification;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Informatives.Modification.Command.Create;

public class CreateInformativeModificationHandler(
    IGenericRepository<InformativeModificationEntity> InformativeModificationRepository,
    IGenericRepository<Informative> InformativeRepository,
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
) : IRequestHandler<CreateInformativeModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateInformativeModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Informative = (
            await InformativeRepository.FindByConditionAsync(c =>
                c.RequestNumber == request.concatedModel.RequestNumber
            )
        ).FirstOrDefault();

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            request.concatedModel.RequestNumber,
            cancellationToken
        );

        // Get the actual tracked entity
        var InformativeModification = await CreateInformativeModificationEntityAsync(
            request,
            Informative,
            cancellationToken
        );

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Informative,
            InformativeModification,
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

        await StartWorkflowAsync(inbox, InformativeModification, cancellationToken);
        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );
        // Build the return model from the entity (or just Map once)
        var model = mapper.Map<InformativeModificationModel>(InformativeModification);

        // If you really need to override/augment parts:
        //  model.InformativeDateModel = mapper.Map<InformativeDateModel>(InformativeModification);
        //model.InformativePlaceModel = mapper.Map<InformativePlaceModel>(InformativeModification);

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
        CreateInformativeModificationCommand request,
        InformativeModificationEntity InformativeModification,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.concatedModel.RequestNumber,
            cancellationToken
        );

        inbox.ShortName = InformativeModification.NameEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
        inbox.FkLocationCategoryId = request.concatedModel.InformativePlace.FKLocationCategoryId;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateInformativeModificationCommand request,
        Informative Informative,
        InformativeModificationEntity InformativeModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );
        var service = await serviceRepository.GetByIdAsync(InformativeModification.FKServiceId, cancellationToken);
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.concatedModel.InformativePlace.FKLocationId,
            cancellationToken
        );

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var inbox = new ApplicationInboxRequest();

        inbox.RequestNumber = InformativeModification.RequestNumber;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.Informative,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );

        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.ParentRequestNumber = Informative.RequestNumber;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.Modification;
        inbox.FKServiceId = (int)request.concatedModel.FKServiceId!;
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
        inbox.FkLocationCategoryId = request.concatedModel.InformativePlace.FKLocationCategoryId;
        inbox.FkLocationId = location?.Id;
        inbox.NameEn = Informative.NameEn;
        inbox.NameAr = Informative.NameAr;
        

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateInformativeModificationCommand request,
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
        CreateInformativeModificationCommand request,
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

    private async Task<InformativeModificationEntity> CreateInformativeModificationEntityAsync(
        CreateInformativeModificationCommand request,
        Informative Informative,
        CancellationToken cancellationToken
    )
    {
        var InformativeModification = new InformativeModificationEntity
        {
            RequestNumber = ServiceType.Informative.GenerateRequestNumber(),
            FKInformativeId = Informative.Id,
            FKLinkedAccountId = userContext.LinkedAccountId!.Value,
        };

        mapper.Map(Informative, InformativeModification);
        mapper.Map(request.concatedModel.Declaration, InformativeModification);
        mapper.Map(request.concatedModel.InformativeDate, InformativeModification);
        mapper.Map(request.concatedModel.InformativePlace, InformativeModification);
        mapper.Map(request.concatedModel.InformativeModifyToggle, InformativeModification);
        mapper.Map(request.concatedModel.InformativeModifyReason, InformativeModification);

        InformativeModification.RequestNumber = ServiceType.Informative.GenerateRequestNumber();
        InformativeModification.Id = 0;

        await InformativeModificationRepository.AddAsync(InformativeModification);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return the tracked entity
        return InformativeModification;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateInformativeModificationCommand request,
        Informative Informative,
        InformativeModificationEntity InformativeModification,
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
                InformativeModification.RequestNumber = request.concatedModel.RequestNumber;
                InformativeModificationRepository.Update(InformativeModification);
            }

            return await UpdateExistingInboxAsync(request, InformativeModification, cancellationToken);
        }
        // FKServiceId = request.concatedModel.InformativeModificationModel.FKServiceId;
        var inbox = await CreateNewInboxAsync(
            request,
            Informative,
            InformativeModification,
            linkedAccount,
            cancellationToken
        );
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = Informative.InternationalAttendeesNumber,
                LocalAttendeesNumber = Informative.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        InformativeModificationEntity InformativeModification,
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
                nameof(ServiceType.Informative),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                InformativeModification.IsDateChanged,
                InformativeModification.IsPlaceChanged
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
