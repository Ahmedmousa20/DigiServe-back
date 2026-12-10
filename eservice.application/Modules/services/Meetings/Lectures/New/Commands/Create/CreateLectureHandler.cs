using System.ComponentModel.DataAnnotations;
using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Lecture.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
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
using LectureTable = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Create;

internal sealed class CreateLectureHandler(
    ILectureRepository LectureRepository,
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
    IGenericRepository<ExternalSpeaker> extrnalSpeakerRepository,
    IServiceRepository serviceRepository,
    ISubLookupRepository subLookupRepository,
    IStatusRepository statusRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IApplicationRequestSharedService applicationRequestSharedService,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateLectureCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateLectureCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Lecture = await CreateLectureEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Lecture,
            linkedAccount,
            cancellationToken
        );

        #region Workflow
        if (!(inbox.FKStatusId == (int)ApplicationRequestStatus.LicenseIssued))
            await StartWorkflowAsync(inbox, Lecture, cancellationToken);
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
        LectureTable Lecture,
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
                nameof(ServiceType.Lecture),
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

    private async Task<LectureTable> CreateLectureEntityAsync(
        CreateLectureCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var Lecture = new LectureTable
        {
            // Resolve the final number before saving speakers and attachments.
            RequestNumber = await IsExistingRequestAsync(request, cancellationToken)
                ? request.Model.RequestNumber!
                : ServiceType.Lecture.GenerateRequestNumber(),
            FKLinkedAccountId = linkedAccount.Id,
            FKServiceId = (int)ServiceType.Lecture,
            Halls = request.Model.MeetingHostPlaceModel.HallIds.Any()
                ? request
                    .Model.MeetingHostPlaceModel.HallIds.Select(hall => new LectureHall { FKHallId = hall.FkHallId })
                    .ToList()
                : new(),
        };
        mapper.Map(request.Model.MeetingRequestApprovalModel, Lecture);
        mapper.Map(request.Model.MeetingRequestDataModel, Lecture);
        mapper.Map(request.Model.MeetingHostPlaceModel, Lecture);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, Lecture);

        //mapper.Map(request.Model.MeetingHostExternalSpeakerModel, Lecture);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, Lecture);
        await LectureRepository.AddAsync(Lecture, cancellationToken);
        if (request.Model.ServiceAttachmentModel.Urls != null && request.Model.ServiceAttachmentModel.Urls.Any())
            await serviceAttachmentRepository.AddRangeAsync(
                request
                    .Model.ServiceAttachmentModel.Urls.Select(x => new ServiceAttachment()
                    {
                        AttachmentUrl = x,
                        RequestNumber = Lecture.RequestNumber,
                    })
                    .ToList()
            );
        var speakerModel = request.Model.MeetingHostExternalSpeakerModel;

        if (speakerModel is null)
            throw new ValidationException("Speaker model is required.");

        if (speakerModel.IsExternalSpeaker)
        {
            // لازم await + لازم ترجع ID أو entity
            var externalSpeaker = await CreateExternalSpeaker(speakerModel, Lecture.RequestNumber, cancellationToken);
        }
        else if (speakerModel.InternalSpeakerId.HasValue)
        {
            Lecture.SpeakerId = speakerModel.InternalSpeakerId.Value;
        }
        else
        {
            throw new ValidationException("You must select an internal speaker or provide external speaker details.");
        }

        return Lecture;
    }

    private async Task<ExternalSpeaker> CreateExternalSpeaker(
        ExternalSpeakerModel model,
        string lectureRequestNumber,
        CancellationToken cancellationToken
    )
    {
        var entity = new ExternalSpeaker()
        {
            RequestNumber = lectureRequestNumber,
            FkCountryId = model.FkCountryId ?? 0,
            FkDocumentTypeId = model.FkDocumentTypeId ?? 0,
            FkNationalityId = model.FkNationalityId ?? 0,
            FullNameAr = model.FullNameAr,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            CountryCodeNumber = model.countryCodeNumber,
            DocumentNumber = model.DocumentNumber,
        };
        await extrnalSpeakerRepository.AddAsync(entity, cancellationToken);
        return entity;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateLectureCommand request,
        LectureTable Lecture,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, Lecture, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, Lecture, linkedAccount, cancellationToken);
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

    private async Task<bool> IsExistingRequestAsync(CreateLectureCommand request, CancellationToken cancellationToken)
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.RequestNumber,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateLectureCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateLectureCommand request,
        LectureTable Lecture,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var service = await applicationRequestSharedService.GetServiceAsync(Lecture.FKServiceId, cancellationToken);
        var city = await applicationRequestSharedService.GetCityAsync(Lecture.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(Lecture.FKLocationId, cancellationToken);
        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        inbox.ShortName = Lecture.NameEn;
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
        inbox.DueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateHijri;
        inbox.IssueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian;
        inbox.FkCityId = Lecture.FKCityId;
        inbox.FkRegionId = Lecture.FKRegionId;
        inbox.FkLocationId = Lecture.FKLocationId;
        inbox.FkLocationCategoryId = Lecture.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateLectureCommand request,
        LectureTable Lecture,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.FindByConditionAsync(
            x => x.Id == (int)ServiceType.Lecture,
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
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );
        var inbox = new ApplicationInboxRequest
        {
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Lecture,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = Lecture.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = Lecture.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            ProcessId = process.Id,
            FKServiceId = Lecture.FKServiceId,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            FkCityId = request.Model.MeetingHostPlaceModel.FKCityId,
            FkLocationId = request.Model.MeetingHostPlaceModel.FKLocationId,
            FkRegionId = request.Model.MeetingHostPlaceModel.FKRegionId,
            NameAr = Lecture.NameAr,
            NameEn = Lecture.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            FkLocationCategoryId = request.Model.MeetingHostPlaceModel.FKLocationCategoryId,
            IssueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian,
            DueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian,
            IssueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateHijri,
            DueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateHijri,
        };

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
        return inbox;
    }
}
