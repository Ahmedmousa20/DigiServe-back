using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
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

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.Create;

internal sealed class CreateGatheringModificationHandler(
    IGatheringRepository gatheringRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper mapper,
    IUserContext userContext,
    IGatheringModificationRepository gatheringModificationRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ILinkedAccountRepository linkedAccountRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IWorkflowService workflowService,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IGenericRepository<GatheringHall> gatheringHallRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateGatheringModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateGatheringModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);

        var gathering = await gatheringRepository.GetByIdAsync(request.Model.FkParentId, cancellationToken);

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            gathering.RequestNumber,
            cancellationToken
        );

        var gatheringModification = await CreateGatheringModificationAsync(request, gathering, cancellationToken);
        var inbox = await HandleApplicationInboxAsync(
            request,
            gathering,
            gatheringModification,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region workflow
        if (((int)inbox.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, gathering, gatheringModification, cancellationToken);
        #endregion

        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );

        #region cron job
        await ApplicationInboxRequestSubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber }
        );
        #endregion

        #region response
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        var applicant = await userProfileRepository.GetUserNamesAsync(userContext.ProfileId.Value, cancellationToken);
        result.FullNameAr = applicant.FullNameAr;
        result.FullNameEn = applicant.FullNameEn;
        #endregion
        return result;
    }

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        Gathering gathering,
        GatheringModification gatheringModification,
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
                true,
                nameof(ServiceType.Gathering),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                gatheringModification.IsDateChanged,
                gatheringModification.IsPlaceChanged
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateGatheringModificationCommand request,
        Gathering gathering,
        GatheringModification gatheringModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, gatheringModification, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(
            request,
            gathering,
            gatheringModification,
            linkedAccount,
            cancellationToken
        );

        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = gathering.InternationalAttendeesNumber,
                LocalAttendeesNumber = gathering.LocalAttendeesNumber,
            },
            cancellationToken
        );

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateGatheringModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber && x.ParentRequestNumber == null,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateGatheringModificationCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<GatheringModification> CreateGatheringModificationAsync(
        CreateGatheringModificationCommand request,
        Gathering gathering,
        CancellationToken cancellationToken
    )
    {
        var existingGatheringModification = new GatheringModification()
        {
            FkGatheringId = request.Model.FkParentId,
            NameAr = gathering.NameAr,
            NameEn = gathering.NameEn,
            ShortName = gathering.ShortName,
            RequestNumber = request.Model.RequestNumber.HasValue()
                ? request.Model.RequestNumber
                : ServiceType.Gathering.GenerateRequestNumber(),
            IsPlaceChanged = request.Model.MeetingModifyToggle.IsPlaceChanged,
            IsDateChanged = request.Model.MeetingModifyToggle.IsDateChanged,
        };

        mapper.Map(request.Model.MeetingRequestApprovalModel, existingGatheringModification);
        mapper.Map(request.Model.MeetingRequestModificationReasonModel, existingGatheringModification);

        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
            mapper.Map(request.Model.MeetingRequestModificationPlaceModel, existingGatheringModification);
        else
        {
            mapper.Map(mapper.Map<MeetingRequestModificationPlaceModel>(gathering), existingGatheringModification);
            var halls = await gatheringHallRepository.FindByConditionAsync(x => x.FKGatheringId == gathering.Id);
            existingGatheringModification.GatheringModificationHalls = halls
                .Select(hall => new GatheringModificationHall { FKHallId = hall.FKHallId })
                .ToList();
        }

        if (request.Model.MeetingModifyToggle.IsDateChanged)
            mapper.Map(request.Model.MeetingRequestModificationDateModel, existingGatheringModification);
        else
            mapper.Map(mapper.Map<GatheringRequestModificationDateModel>(gathering), existingGatheringModification);

        await gatheringModificationRepository.AddAsync(existingGatheringModification, cancellationToken);
        return existingGatheringModification;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateGatheringModificationCommand request,
        GatheringModification gatheringModification,
        CancellationToken cancellationToken
    )
    {
        ApplicationInboxRequest? inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkLocationCategoryId = request.Model.MeetingRequestModificationPlaceModel.FKLocationCategoryId;
        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
        {
            var city = await GetCityAsync(request.Model, cancellationToken);
            inbox.CityAr = city?.SubLookupAr;
            inbox.CityEn = city?.SubLookupEn;
        }
        if (request.Model.MeetingModifyToggle.IsDateChanged)
        {
            mapper.Map(request.Model.MeetingRequestModificationDateModel, inbox);
        }
        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateGatheringModificationCommand request,
        Gathering gathering,
        GatheringModification gatheringModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.GetByIdAsync((int)ServiceType.Gathering, cancellationToken);

        var city = await subLookupRepository.GetByIdAsync(
            request.Model.MeetingRequestModificationPlaceModel.FKCityId ?? gathering.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == (request.Model.MeetingRequestModificationPlaceModel.FKLocationId ?? gathering.FKLocationId),
            cancellationToken
        );
        var process = await enumValueRepository.GetByIdAsync(
            (int)RequestProcessType.ModificationRequest,
            cancellationToken
        );

        var inbox = new ApplicationInboxRequest
        {
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Gathering,
                ApplicationProcessType.Modification,
                cancellationToken: cancellationToken
            ),
            ProcessId = process.Id,
            FkCompanyId = userContext.CompanyId.Value,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = gatheringModification.RequestNumber,
            ParentRequestNumber = gathering.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = gatheringModification.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Gathering,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            NameAr = gatheringModification.NameAr,
            NameEn = gatheringModification.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            Visible = true,
            EntityTypeId = linkedAccount.EntityType.Id,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            FkLocationCategoryId = request.Model.MeetingRequestModificationPlaceModel.FKLocationCategoryId,
            FkLocationId=location.Id
        };

        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        mapper.Map(request.Model.MeetingRequestModificationDateModel, inbox);
        mapper.Map(request.Model.MeetingRequestApprovalModel, inbox);
        return await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task<SubLookup> GetCityAsync(
        CreateGatheringModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }
}
