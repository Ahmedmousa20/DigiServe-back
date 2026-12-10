using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Extensions;
using core.Models.Services;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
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
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Create;

internal sealed class CreateGatheringHandler(
    IGatheringRepository gatheringRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper mapper,
    IUserContext userContext,
    ILinkedAccountRepository linkedAccountRepository,
    IWorkflowService workflowService,
    IGenericRepository<EnumValue> enumValueRepository,
    IServiceRepository serviceRepository,
    ISubLookupRepository subLookupRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IStatusRepository statusRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateGatheringCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateGatheringCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var gathering = await CreateGatheringEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            gathering,
            linkedAccount,
            cancellationToken
        );

        #region Workflow
        if (!(inbox.FKStatusId == (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, gathering, cancellationToken);
        #endregion

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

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
        #endregion

        return result;
    }

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        Gathering gathering,
        CancellationToken cancellationToken = default
    )
    {
        var isGovernmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                isGovernmental,
                nameof(ServiceType.Gathering),
                RequestProcessType.New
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

    private async Task<Gathering> CreateGatheringEntityAsync(
        CreateGatheringCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var gathering = new Gathering
        {
            // Resolve the final number before saving attachments.
            RequestNumber = await IsExistingRequestAsync(request, cancellationToken)
                ? request.Model.RequestNumber!
                : ServiceType.Gathering.GenerateRequestNumber(),
            FKLinkedAccountId = linkedAccount.Id,
            FKServiceId = (int)ServiceType.Gathering,
            Halls = request.Model.MeetingHostPlaceModel.HallIds.Any()
                ? request
                    .Model.MeetingHostPlaceModel.HallIds.Select(hall => new GatheringHall { FKHallId = hall.FkHallId })
                    .ToList()
                : new(),
        };
        mapper.Map(request.Model.MeetingRequestApprovalModel, gathering);
        mapper.Map(request.Model.MeetingRequestDataModel, gathering);
        mapper.Map(request.Model.MeetingHostPlaceModel, gathering);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, gathering);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, gathering);
        await gatheringRepository.AddAsync(gathering, cancellationToken);
        if (request.Model.ServiceAttachmentModel.Urls != null && request.Model.ServiceAttachmentModel.Urls.Any())
            await serviceAttachmentRepository.AddRangeAsync(
                request
                    .Model.ServiceAttachmentModel.Urls.Select(x => new ServiceAttachment()
                    {
                        AttachmentUrl = x,
                        RequestNumber = gathering.RequestNumber,
                    })
                    .ToList()
            );

        return gathering;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateGatheringCommand request,
        Gathering gathering,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, gathering, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, gathering, linkedAccount, cancellationToken);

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

    private async Task<bool> IsExistingRequestAsync(CreateGatheringCommand request, CancellationToken cancellationToken)
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateGatheringCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateGatheringCommand request,
        Gathering gathering,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var service = await applicationRequestSharedService.GetServiceAsync(gathering.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(gathering.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            gathering.FKLocationId,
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

        inbox.ShortName = gathering.NameEn;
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
        inbox.IssueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateHijri;
        inbox.DueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.DueDateHijri;
        inbox.IssueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.DueDateGregorian;
        inbox.FkCityId = gathering.FKCityId;
        inbox.FkRegionId = gathering.FKRegionId;
        inbox.FkLocationId = gathering.FKLocationId;
        inbox.FkLocationCategoryId = gathering.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateGatheringCommand request,
        Gathering gathering,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.FindByConditionAsync(
            x => x.Id == (int)ServiceType.Gathering,
            cancellationToken
        );

        var city = await subLookupRepository.FindByConditionAsync(
            x => x.Id == request.Model.MeetingHostPlaceModel.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.Model.MeetingHostPlaceModel.FKLocationId,
            cancellationToken
        );
        var status = new Status();
        if (_isGovernmentalAccount && gathering.GuaranteeingDirectLicenseIssuanceForGovernmentAgency())
        {
            status = await applicationRequestSharedService.GetStatusAsync(
                (int)ApplicationRequestStatus.LicenseIssued,
                cancellationToken
            );
        }
        else
        {
            status = await applicationRequestSharedService.GetStatusAsync(
                (int)ApplicationRequestStatus.PendingRequestSelection,
                cancellationToken
            );
        }
        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);
        var inbox = new ApplicationInboxRequest
        {
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Gathering,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = gathering.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = gathering.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            ProcessId = process.Id,
            FKServiceId = gathering.FKServiceId,
            IssueDateGregorian = gathering.IssueDateGregorian,
            DueDateGregorian = gathering.DueDateGregorian,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            FkCityId = request.Model.MeetingHostPlaceModel.FKCityId,
            FkLocationId = request.Model.MeetingHostPlaceModel.FKLocationId,
            FkRegionId = request.Model.MeetingHostPlaceModel.FKRegionId,
            NameAr = gathering.NameAr,
            NameEn = gathering.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
        };

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
        return inbox;
    }
}
