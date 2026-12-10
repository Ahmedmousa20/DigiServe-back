using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Extensions;
using core.Models.Services;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Migrate;

internal sealed class MigrateGatheringHandler(
    IGatheringRepository GatheringRepository,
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
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository
) : IRequestHandler<MigrateGatheringCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        MigrateGatheringCommand request,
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

        var Gathering = await MigrateGatheringEntityAsync(request, user, linkedAccount, cancellationToken);
        ApplicationInboxRequest inbox = await CreateNewInboxAsync(
            request,
            Gathering,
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

    private async Task<Gathering> MigrateGatheringEntityAsync(
        MigrateGatheringCommand request,
        UserProfile user,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var gathering = new Gathering
        {
            RequestNumber = request.Model.RequestNumber,
            FKLinkedAccountId = linkedAccount.Id,
            FKServiceId = (int)ServiceType.Internship,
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
        gathering.CreationUserId = user.Id;
        gathering.CreationDate = request.Model.CreationDate;
        var result = await GatheringRepository.AddAsync(gathering, cancellationToken);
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
        return result;
    }

    private async Task<bool> IsExistingRequestAsync(
        MigrateGatheringCommand request,
        CancellationToken cancellationToken
    )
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
        MigrateGatheringCommand request,
        Gathering gathering,
        LinkedAccount linkedAccount,
        UserProfile user,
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
        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);

        var inbox = new ApplicationInboxRequest
        {
            ApplicationNumber = request.Model.ApplicationNumber,
            //FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityTypeId,
            ServiceNameAr = service.NameAr,
            ServiceNameEn = service.Name,
            RequestNumber = gathering.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = gathering.ShortName,
            FKStatusId = request.Model.FKStatusId,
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
}
