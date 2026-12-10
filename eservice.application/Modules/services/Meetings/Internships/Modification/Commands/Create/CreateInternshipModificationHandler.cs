using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using infra.Repository.Modules.Services.Meetings.Internships.New;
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

namespace services.Modules.services.Meetings.Internships.Modification.Commands.Create;

internal sealed class CreateInternshipModificationHandler(
    IInternshipRepository internshipRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper mapper,
    IUserContext userContext,
    IInternshipModificationRepository internshipModificationRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ILinkedAccountRepository linkedAccountRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IWorkflowService workflowService,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IGenericRepository<InternshipHall> internshipHallRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateInternshipModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateInternshipModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);

        var internship = await internshipRepository.GetByIdAsync(request.Model.FKParentId, cancellationToken);

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            internship.RequestNumber,
            cancellationToken
        );

        var internshipModification = await CreateInternshipModificationAsync(request, internship, cancellationToken);
        var inbox = await HandleApplicationInboxAsync(
            request,
            internship,
            internshipModification,
            linkedAccount,
            cancellationToken
        );

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region Workflow
        if (((int)inbox.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, internship, internshipModification, cancellationToken);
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
        Internship internship,
        InternshipModification internshipModification,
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
                nameof(ServiceType.Internship),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                internshipModification.IsDateChanged,
                internshipModification.IsPlaceChanged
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
        CreateInternshipModificationCommand request,
        Internship internship,
        InternshipModification internshipModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, internshipModification, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(
            request,
            internship,
            internshipModification,
            linkedAccount,
            cancellationToken
        );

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
        CreateInternshipModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber && x.ParentRequestNumber == null,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(
        CreateInternshipModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<InternshipModification> CreateInternshipModificationAsync(
        CreateInternshipModificationCommand request,
        Internship internship,
        CancellationToken cancellationToken
    )
    {
        var existingInternshipModification = new InternshipModification()
        {
            FkInternshipId = request.Model.FKParentId,
            NameAr = internship.NameAr,
            NameEn = internship.NameEn,
            ShortName = internship.ShortName,
            RequestNumber = ServiceType.Internship.GenerateRequestNumber(),
            IsPlaceChanged = request.Model.MeetingModifyToggle.IsPlaceChanged,
            IsDateChanged = request.Model.MeetingModifyToggle.IsDateChanged,
        };

        mapper.Map(request.Model.MeetingRequestApprovalModel, existingInternshipModification);
        mapper.Map(request.Model.MeetingRequestModificationReasonModel, existingInternshipModification);

        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
            mapper.Map(request.Model.MeetingRequestModificationPlaceModel, existingInternshipModification);
        else
        {
            mapper.Map(mapper.Map<MeetingRequestModificationPlaceModel>(internship), existingInternshipModification);
            var halls = await internshipHallRepository.FindByConditionAsync(x => x.FKInternshipId == internship.Id);
            existingInternshipModification.InternshipModificationHalls = halls
                .Select(hall => new InternshipModificationHall { FKHallId = hall.FKHallId })
                .ToList();
        }

        if (request.Model.MeetingModifyToggle.IsDateChanged)
            mapper.Map(request.Model.MeetingRequestModificationDateModel, existingInternshipModification);
        else
            mapper.Map(mapper.Map<InternshipRequestModificationDateModel>(internship), existingInternshipModification);

        await internshipModificationRepository.AddAsync(existingInternshipModification, cancellationToken);
        return existingInternshipModification;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateInternshipModificationCommand request,
        InternshipModification internshipModification,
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
        inbox.FkLocationId = location?.Id ?? request.Model.MeetingRequestModificationPlaceModel.FKLocationId;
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
        CreateInternshipModificationCommand request,
        Internship internship,
        InternshipModification internshipModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.GetByIdAsync((int)ServiceType.Internship, cancellationToken);

        var city = await subLookupRepository.GetByIdAsync(
            request.Model.MeetingRequestModificationPlaceModel.FKCityId ?? internship.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == (request.Model.MeetingRequestModificationPlaceModel.FKLocationId ?? internship.FKLocationId),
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
                ServiceType.Internship,
                ApplicationProcessType.Modification,
                cancellationToken: cancellationToken
            ),
            ProcessId = process.Id,
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = internshipModification.RequestNumber,
            ParentRequestNumber = internship.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = internshipModification.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Internship,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            NameAr = internshipModification.NameAr,
            NameEn = internshipModification.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            Visible = true,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            FkLocationCategoryId = request.Model.MeetingRequestModificationPlaceModel.FKLocationCategoryId,
            FkLocationId = location.Id
        };
        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        mapper.Map(request.Model.MeetingRequestModificationDateModel, inbox);
        mapper.Map(request.Model.MeetingRequestApprovalModel, inbox);
        return await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task<core.Entities.Lookup.SubLookup> GetCityAsync(
        CreateInternshipModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }
}
