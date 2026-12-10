using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Extensions;
using core.Models.Services;
using core.Models.services.Exhibition.Informatives;
using core.Models.services.Exhibition.Informatives.Steps;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using Quartz;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Migrate;

public class MigrateInformativeHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Informative> informativeRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<core.Entities.Master.Service> serviceRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    IWorkflowService workflowService,
    IApplicationRequestSharedService applicationRequestSharedService,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard
) : IRequestHandler<MigrateInformativeCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        MigrateInformativeCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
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

        var informative = await CreateInformativeEntityAsync(request, linkedAccount, user, cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            informative,
            linkedAccount,
            user,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        informative.ProcessInstanceId = Guid.NewGuid().ToString();

        await unitOfWork.SaveChangesAsyncForServicesMigrate(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        var model = new InformativeModel
        {
            InformativeMainData = mapper.Map<InformativeMainDataModel>(informative),
            InformativeAttendance = mapper.Map<InformativeAttendanceModel>(informative),
            InformativeDate = mapper.Map<InformativeDateModel>(informative),
            InformativeEventManager = mapper.Map<InformativeEventManagerModel>(informative),
            InformativePlace = mapper.Map<InformativePlaceModel>(informative),
            ServiceAttachmentModel = request.Model.ServiceAttachmentModel,
        };

        #region response
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        result.FullNameAr = "";
        result.FullNameEn = "";
        return result;
        #endregion
    }

    private async Task<bool> IsExistingRequestAsync(
        MigrateInformativeCommand request,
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

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Informative> CreateInformativeEntityAsync(
        MigrateInformativeCommand request,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var informative = new Informative();
        mapper.Map(request.Model.InformativeAttendance, informative);
        mapper.Map(request.Model.InformativeEventManager, informative);
        mapper.Map(request.Model.InformativeMainData, informative);
        mapper.Map(request.Model.InformativePlace, informative);
        mapper.Map(request.Model.InformativeDate, informative);
        mapper.Map(request.Model.TermsAndConditionsAgreement, informative);
        informative.RequestNumber = request.Model.RequestNumber;
        informative.FKLinkedAccountId = linkedAccount.Id;
        informative.CreationDate = request.Model.CreationDate;
        informative.CreationUserId = user.Id;

        await informativeRepository.AddAsync(informative);

        return informative;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        MigrateInformativeCommand request,
        Informative informative,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var inbox = await CreateNewInboxAsync(request, informative, linkedAccount, user, cancellationToken);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        MigrateInformativeCommand request,
        Informative informative,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            (int)ServiceType.Informative,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(informative.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            informative.FKLocationId,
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

        var inbox = new ApplicationInboxRequest
        {
            ApplicationNumber = request.Model.ApplicationNumber,
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = informative.RequestNumber,
            CityAr = city?.LookupAr ?? informative.City,
            CityEn = city?.LookupEn ?? informative.City,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Informative,
            IssueDateGregorian = request.Model.InformativeDate.IssueDateGregorian,
            DueDateGregorian = request.Model.InformativeDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.InformativePlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.InformativePlace.LocationDescription,
            FkCityId = request.Model.InformativePlace.FKCityId,
            FkLocationId = request.Model.InformativePlace.FKLocationId,
            FkRegionId = request.Model.InformativePlace.FKRegionId,
            NameAr = request.Model.InformativeMainData.NameAr,
            NameEn = request.Model.InformativeMainData.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessId = (int)RequestProcessType.New,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            TimeProcessing = 50,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            //FkCompanyId = userContext.CompanyId!.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            FkLinkedAccountId = linkedAccount.Id,
            CreationDate = request.Model.CreationDate,
            CreationUserId = user.Id,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }
}
