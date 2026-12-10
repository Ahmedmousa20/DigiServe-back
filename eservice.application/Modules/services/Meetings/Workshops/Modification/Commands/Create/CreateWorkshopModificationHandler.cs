using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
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

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.Create;

internal sealed class CreateWorkshopModificationHandler(
    IWorkshopRepository workshopRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper mapper,
    IUserContext userContext,
    IWorkshopModificationRepository workshopModificationRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ILinkedAccountRepository linkedAccountRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IWorkflowService workflowService,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IGenericRepository<WorkshopHall> workshopHallRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateWorkshopModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateWorkshopModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);

        var workshop = await workshopRepository.GetByIdAsync(request.Model.FKParentId, cancellationToken);

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            workshop.RequestNumber,
            cancellationToken
        );

        var workshopModification = await CreateWorkshopModificationAsync(request, workshop, cancellationToken);
        var inbox = await HandleApplicationInboxAsync(
            request,
            workshop,
            workshopModification,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region Workflow
        if (((int)inbox.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, workshop, workshopModification, cancellationToken);
        #endregion

        await unitOfWork.SaveChangesAsync(cancellationToken);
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
        Workshop workshop,
        WorkshopModification workshopModification,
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
                nameof(ServiceType.Workshop),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                workshopModification.IsDateChanged,
                workshopModification.IsPlaceChanged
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
        CreateWorkshopModificationCommand request,
        Workshop workshop,
        WorkshopModification workshopModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, workshopModification, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(
            request,
            workshop,
            workshopModification,
            linkedAccount,
            cancellationToken
        );

        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = workshop.InternationalAttendeesNumber,
                LocalAttendeesNumber = workshop.LocalAttendeesNumber,
            },
            cancellationToken
        );

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateWorkshopModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber && x.ParentRequestNumber == null,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateWorkshopModificationCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<WorkshopModification> CreateWorkshopModificationAsync(
        CreateWorkshopModificationCommand request,
        Workshop workshop,
        CancellationToken cancellationToken
    )
    {
        var existingWorkshopModification = new WorkshopModification()
        {
            FkWorkshopId = request.Model.FKParentId,
            NameAr = workshop.NameAr,
            NameEn = workshop.NameEn,
            ShortName = workshop.ShortName,
            RequestNumber = request.Model.RequestNumber.HasValue()
                ? request.Model.RequestNumber
                : ServiceType.Workshop.GenerateRequestNumber(),
            IsPlaceChanged = request.Model.MeetingModifyToggle.IsPlaceChanged,
            IsDateChanged = request.Model.MeetingModifyToggle.IsDateChanged,
        };

        mapper.Map(request.Model.MeetingRequestApprovalModel, existingWorkshopModification);
        mapper.Map(request.Model.MeetingRequestModificationReasonModel, existingWorkshopModification);

        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
            mapper.Map(request.Model.MeetingRequestModificationPlaceModel, existingWorkshopModification);
        else
        {
            mapper.Map(mapper.Map<MeetingRequestModificationPlaceModel>(workshop), existingWorkshopModification);

            var halls = await workshopHallRepository.FindByConditionAsync(x => x.FKWorkshopId == workshop.Id);
            existingWorkshopModification.WorkshopModificationHalls = halls
                .Select(hall => new WorkshopModificationHall { FKHallId = hall.FKHallId })
                .ToList();
        }

        if (request.Model.MeetingModifyToggle.IsDateChanged)
            mapper.Map(request.Model.MeetingRequestModificationDateModel, existingWorkshopModification);
        else
            mapper.Map(mapper.Map<WorkshopRequestModificationDateModel>(workshop), existingWorkshopModification);

        await workshopModificationRepository.AddAsync(existingWorkshopModification, cancellationToken);
        return existingWorkshopModification;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateWorkshopModificationCommand request,
        WorkshopModification workshopModification,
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
        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == (request.Model.MeetingRequestModificationPlaceModel.FKLocationId),
            cancellationToken
        );
        inbox.FkLocationCategoryId = request.Model.MeetingRequestModificationPlaceModel.FKLocationCategoryId;
        inbox.FkLocationId = location?.Id ?? request.Model.MeetingRequestModificationPlaceModel.FKLocationId;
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
        CreateWorkshopModificationCommand request,
        Workshop workshop,
        WorkshopModification workshopModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.GetByIdAsync((int)ServiceType.Workshop, cancellationToken);

        var city = await subLookupRepository.GetByIdAsync(
            request.Model.MeetingRequestModificationPlaceModel.FKCityId ?? workshop.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == (request.Model.MeetingRequestModificationPlaceModel.FKLocationId ?? workshop.FKLocationId),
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
                ServiceType.Workshop,
                ApplicationProcessType.Modification,
                cancellationToken: cancellationToken
            ),
            ProcessId = process.Id,
            EntityTypeId = linkedAccount.EntityType.Id,
            FkCompanyId = userContext.CompanyId.Value,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = workshopModification.RequestNumber,
            ParentRequestNumber = workshop.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = workshopModification.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Workshop,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            NameAr = workshopModification.NameAr,
            NameEn = workshopModification.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            Visible = true,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            FkLocationCategoryId = request.Model.MeetingRequestModificationPlaceModel.FKLocationCategoryId,
            FkLocationId = request.Model.MeetingRequestModificationPlaceModel.FKLocationId,
        };
        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        mapper.Map(request.Model.MeetingRequestModificationDateModel, inbox);
        mapper.Map(request.Model.MeetingRequestApprovalModel, inbox);
        return await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task<SubLookup> GetCityAsync(
        CreateWorkshopModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }
}
