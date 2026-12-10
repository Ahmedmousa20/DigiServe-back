using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Exceptions;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Entities.Services.Meetings.Lecture.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using Services.Error;
using static core.Enum.Enum;
using LectureTable = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Create;

internal sealed class CreateLectureModificationHandler(
    ILectureRepository LectureRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper mapper,
    IUserContext userContext,
    ILectureModificationRepository LectureModificationRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ILinkedAccountRepository linkedAccountRepository,
    ISubLookupRepository subLookupRepository,
    IServiceRepository serviceRepository,
    IWorkflowService workflowService,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IGenericRepository<LectureHall> lectureHallRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateLectureModificationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateLectureModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);

        var Lecture = await LectureRepository.GetByIdAsync(request.Model.FKParentId, cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.NotFound);

        await applicationInboxRequestCreationPolicyGuard.EnsureModificationRequestAllowedAsync(
            Lecture.RequestNumber,
            cancellationToken
        );

        var LectureModification = await CreateLectureModificationAsync(request, Lecture, cancellationToken);

        var inbox = await HandleApplicationInboxAsync(
            request,
            Lecture,
            LectureModification,
            linkedAccount,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region Workflow
        if (((int)inbox.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, Lecture, LectureModification, cancellationToken);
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
        LectureTable Lecture,
        LectureModification lectureModification,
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
                nameof(ServiceType.Lecture),
                RequestProcessType.ModificationRequest,
                true,
                (ApplicationRequestStatus)applicationInboxRequest.FKStatusId
                    == ApplicationRequestStatus.PendingInvoicePayment,
                false,
                lectureModification.IsDateChanged,
                lectureModification.IsPlaceChanged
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
        CreateLectureModificationCommand request,
        LectureTable Lecture,
        LectureModification LectureModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, LectureModification, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, Lecture, LectureModification, linkedAccount, cancellationToken);

        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = Lecture.InternationalAttendeesNumber,
                LocalAttendeesNumber = Lecture.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateLectureModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber && x.ParentRequestNumber == null,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateLectureModificationCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<LectureModification> CreateLectureModificationAsync(
        CreateLectureModificationCommand request,
        LectureTable Lecture,
        CancellationToken cancellationToken
    )
    {
        var existingLectureModification = new LectureModification()
        {
            FkLectureId = request.Model.FKParentId,
            NameAr = Lecture.NameAr,
            NameEn = Lecture.NameEn,
            ShortName = Lecture.ShortName,
            RequestNumber = request.Model.RequestNumber.HasValue()
                ? request.Model.RequestNumber
                : ServiceType.Lecture.GenerateRequestNumber(),
            IsPlaceChanged = request.Model.MeetingModifyToggle.IsPlaceChanged,
            IsDateChanged = request.Model.MeetingModifyToggle.IsDateChanged,
        };

        mapper.Map(request.Model.MeetingRequestApprovalModel, existingLectureModification);
        mapper.Map(request.Model.MeetingRequestModificationReasonModel, existingLectureModification);

        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
            mapper.Map(request.Model.MeetingRequestModificationPlaceModel, existingLectureModification);
        else
        {
            mapper.Map(mapper.Map<MeetingRequestModificationPlaceModel>(Lecture), existingLectureModification);
            var halls = await lectureHallRepository.FindByConditionAsync(x => x.FKLectureId == Lecture.Id);
            existingLectureModification.LectureModificationHalls = halls
                .Select(hall => new LectureModificationHall { FKHallId = hall.FKHallId })
                .ToList();
        }

        if (request.Model.MeetingModifyToggle.IsDateChanged)
            mapper.Map(request.Model.MeetingRequestModificationDateModel, existingLectureModification);
        else
            mapper.Map(mapper.Map<MeetingRequestModificationDateModel>(Lecture), existingLectureModification);

        await LectureModificationRepository.AddAsync(existingLectureModification, cancellationToken);
        return existingLectureModification;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateLectureModificationCommand request,
        LectureModification LectureModification,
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
            mapper.Map(request.Model.MeetingRequestModificationDateModel, inbox);
        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateLectureModificationCommand request,
        LectureTable Lecture,
        LectureModification LectureModification,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.GetByIdAsync((int)ServiceType.Lecture, cancellationToken);

        var city = await subLookupRepository.GetByIdAsync(
            request.Model.MeetingRequestModificationPlaceModel.FKCityId ?? Lecture.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == (request.Model.MeetingRequestModificationPlaceModel.FKLocationId ?? Lecture.FKLocationId),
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
                ServiceType.Lecture,
                ApplicationProcessType.Modification,
                cancellationToken: cancellationToken
            ),
            ProcessId = process.Id,
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = LectureModification.RequestNumber,
            ParentRequestNumber = Lecture.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = LectureModification.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Lecture,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            NameAr = LectureModification.NameAr,
            NameEn = LectureModification.NameEn,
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
        CreateLectureModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }
}
