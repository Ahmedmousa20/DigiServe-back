using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Internships.New;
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
using infra.Repository.Modules.Services.Meetings.Internships.New;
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

namespace services.Modules.services.Meetings.Internships.New.Commands.Create;

internal sealed class CreateInternshipHandler(
    IInternshipRepository internshipRepository,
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
    IStatusRepository statusRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IApplicationRequestSharedService applicationRequestSharedService,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateInternshipCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateInternshipCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var internship = await CreateInternshipEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            internship,
            linkedAccount,
            cancellationToken
        );

        #region Workflow
        if (!(inbox.FKStatusId == (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, internship, cancellationToken);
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
        Internship internship,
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
                nameof(ServiceType.Internship),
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

    private async Task<Internship> CreateInternshipEntityAsync(
        CreateInternshipCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var internship = new Internship
        {
            // Resolve the final number before saving attachments.
            RequestNumber = await IsExistingRequestAsync(request, cancellationToken)
                ? request.Model.RequestNumber!
                : ServiceType.Internship.GenerateRequestNumber(),
            FKLinkedAccountId = linkedAccount.Id,
            FKServiceId = (int)ServiceType.Internship,
            Halls = request.Model.MeetingHostPlaceModel.HallIds.Any()
                ? request
                    .Model.MeetingHostPlaceModel.HallIds.Select(hall => new InternshipHall { FKHallId = hall.FkHallId })
                    .ToList()
                : new(),
        };
        mapper.Map(request.Model.MeetingRequestApprovalModel, internship);
        mapper.Map(request.Model.MeetingRequestDataModel, internship);
        mapper.Map(request.Model.MeetingHostPlaceModel, internship);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, internship);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, internship);
        await internshipRepository.AddAsync(internship, cancellationToken);
        if (request.Model.ServiceAttachmentModel.Urls != null && request.Model.ServiceAttachmentModel.Urls.Any())
            await serviceAttachmentRepository.AddRangeAsync(
                request
                    .Model.ServiceAttachmentModel.Urls.Select(x => new ServiceAttachment()
                    {
                        AttachmentUrl = x,
                        RequestNumber = internship.RequestNumber,
                    })
                    .ToList()
            );

        return internship;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateInternshipCommand request,
        Internship internship,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, internship, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, internship, linkedAccount, cancellationToken);

        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = internship.InternationalAttendeesNumber,
                LocalAttendeesNumber = internship.LocalAttendeesNumber,
            },
            cancellationToken
        );

        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateInternshipCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateInternshipCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateInternshipCommand request,
        Internship internship,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(internship.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(internship.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            internship.FKLocationId,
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

        inbox.ShortName = internship.NameEn;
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
        inbox.FkCityId = internship.FKCityId;
        inbox.FkRegionId = internship.FKRegionId;
        inbox.FkLocationId = internship.FKLocationId;
        inbox.FkLocationCategoryId = internship.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateInternshipCommand request,
        Internship internship,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.FindByConditionAsync(
            x => x.Id == (int)ServiceType.Internship,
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
        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);

        var inbox = new ApplicationInboxRequest
        {
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Internship,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = internship.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = internship.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            ProcessId = process.Id,
            FKServiceId = internship.FKServiceId,
            IssueDateGregorian = internship.IssueDateGregorian,
            DueDateGregorian = internship.DueDateGregorian,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            FkCityId = request.Model.MeetingHostPlaceModel.FKCityId,
            FkLocationId = request.Model.MeetingHostPlaceModel.FKLocationId,
            FkRegionId = request.Model.MeetingHostPlaceModel.FKRegionId,
            NameAr = internship.NameAr,
            NameEn = internship.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            FkLocationCategoryId = request.Model.MeetingHostPlaceModel.FKLocationCategoryId,
        };

        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
        return inbox;
    }
}
