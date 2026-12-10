using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Workshops;
using core.Extensions;
using core.Models.Services;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.New.Commands.Migrate;

internal sealed class MigrateWorkshopHandler(
    IWorkshopRepository workshopRepository,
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
) : IRequestHandler<MigrateWorkshopCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        MigrateWorkshopCommand request,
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

        var workshop = await MigrateWorkshopEntityAsync(request, user, cancellationToken);
        ApplicationInboxRequest inbox = await CreateNewInboxAsync(
            request,
            workshop,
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

    private async Task<Workshop> MigrateWorkshopEntityAsync(
        MigrateWorkshopCommand request,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var workshop = mapper.Map<Workshop>(request.Model);
        mapper.Map(request.Model.MeetingRequestApprovalModel, workshop);
        mapper.Map(request.Model.MeetingRequestDataModel, workshop);
        mapper.Map(request.Model.MeetingHostPlaceModel, workshop);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, workshop);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, workshop);
        workshop.CreationUserId = user.Id;
        workshop.CreationDate = request.Model.CreationDate;
        var result = await workshopRepository.AddAsync(workshop, cancellationToken);
        if (request.Model.ServiceAttachmentModel.Urls != null && request.Model.ServiceAttachmentModel.Urls.Any())
            await serviceAttachmentRepository.AddRangeAsync(
                request
                    .Model.ServiceAttachmentModel.Urls.Select(x => new ServiceAttachment()
                    {
                        AttachmentUrl = x,
                        RequestNumber = workshop.RequestNumber,
                    })
                    .ToList()
            );
        return result;
    }

    private async Task<bool> IsExistingRequestAsync(MigrateWorkshopCommand request, CancellationToken cancellationToken)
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
        MigrateWorkshopCommand request,
        Workshop workshop,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var service = await serviceRepository.FindByConditionAsync(
            x => x.Id == (int)ServiceType.Workshop,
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
            RequestNumber = workshop.RequestNumber,
            CityAr = city.SubLookupAr,
            CityEn = city.SubLookupEn,
            ShortName = workshop.ShortName,
            FKStatusId = request.Model.FKStatusId,
            ProcessId = process.Id,
            FKServiceId = workshop.FKServiceId,
            IssueDateGregorian = workshop.IssueDateGregorian,
            DueDateGregorian = workshop.DueDateGregorian,
            HostPlaceAr = location.NameAr,
            HostPlaceEn = location.NameEn,
            FkCityId = request.Model.MeetingHostPlaceModel.FKCityId,
            FkLocationId = request.Model.MeetingHostPlaceModel.FKLocationId,
            FkRegionId = request.Model.MeetingHostPlaceModel.FKRegionId,
            NameAr = workshop.NameAr,
            NameEn = workshop.NameEn,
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
