using System.ComponentModel.DataAnnotations;
using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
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
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Migrate;

internal sealed class MigrateLectureHandler(
    ILectureRepository LectureRepository,
    IUnitOfWork unitOfWork,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IUserContext userContext,
    IMapper mapper,
    IUserProfileRepository userProfileRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IServiceRepository serviceRepository,
    ISubLookupRepository subLookupRepository,
    IStatusRepository statusRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<ExternalSpeaker> extrnalSpeakerRepository
) : IRequestHandler<MigrateLectureCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        MigrateLectureCommand request,
        CancellationToken cancellationToken
    )
    {
        var isExisting = await IsExistingRequestAsync(request, cancellationToken);
        if (isExisting)
            return default;

        var user = await userProfileRepository.FindByConditionAsync(
            x => x.FkUserId == request.Model.NetCreationUserId,
            cancellationToken
        );
        var linkedAccount = (
            await linkedAccountRepository.GetWithIncludesAndConditionAsync(
                x => x.UserProfileId == user.Id,
                x => x.EntityType
            )
        ).FirstOrDefault();

        var Lecture = await MigrateLectureEntityAsync(request, linkedAccount, user, cancellationToken);
        ApplicationInboxRequest inbox = await CreateNewInboxAsync(
            request,
            Lecture,
            linkedAccount,
            user,
            cancellationToken
        );
        await unitOfWork.SaveChangesAsyncForServicesMigrate(cancellationToken);
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        result.FullNameAr = "";
        result.FullNameEn = "";
        return result;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Lecture> MigrateLectureEntityAsync(
        MigrateLectureCommand request,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var Lecture = new Lecture
        {
            RequestNumber = request.Model.RequestNumber,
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
        Lecture.CreationDate = request.Model.CreationDate;
        Lecture.CreationUserId = user.Id;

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

    private async Task<bool> IsExistingRequestAsync(MigrateLectureCommand request, CancellationToken cancellationToken)
    {
        return request.Model.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x =>
                    x.RequestNumber == request.Model.RequestNumber
                    || x.ApplicationNumber == request.Model.ApplicationNumber,
                cancellationToken
            );
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        MigrateLectureCommand request,
        Lecture Lecture,
        LinkedAccount linkedAccount,
        UserProfile user,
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

        var inbox = new ApplicationInboxRequest
        {
            ApplicationNumber = request.Model.ApplicationNumber,
            //FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityTypeId,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = Lecture.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = Lecture.ShortName,
            FKStatusId = request.Model.FKStatusId,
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
            FkLinkedAccountId = linkedAccount.Id,
            CreationDate = request.Model.CreationDate,
            CreationUserId = user.Id,
        };

        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;

        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
        return inbox;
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
}
