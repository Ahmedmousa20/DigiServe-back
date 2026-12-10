using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Exhbition.Consumptives.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using Quartz;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Migrate;

public class MigrateConsumptiveHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Consumptive> ConsumptiveRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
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
    IConsumptiveRepository consumptiveRepository,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard
) : IRequestHandler<MigrateConsumptiveCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        MigrateConsumptiveCommand request,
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
        var Consumptive = await CreateConsumptiveEntityAsync(request, linkedAccount, user, cancellationToken);
        //await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            Consumptive,
            linkedAccount,
            user,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        await unitOfWork.SaveChangesAsyncForServicesMigrate(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var model = new CreateConsumptiveModel
        {
            ConsumptiveClassificationAndTitle = mapper.Map<ConsumptiveClassificationAndTitleModel>(Consumptive),
            ConsumptiveAttendance = mapper.Map<ConsumptiveAttendanceModel>(Consumptive),
            ConsumptiveDate = mapper.Map<ConsumptiveDateModel>(Consumptive),
            ConsumptiveOwnerAndStaff = mapper.Map<ConsumptiveOwnerAndStaffModel>(Consumptive),
            ConsumptivePlace = mapper.Map<ConsumptivePlaceModel>(Consumptive),
            ConsumptiveParticipantsData = mapper.Map<ConsumptiveParticipantsDataModel>(Consumptive),
            ServiceAttachmentModel = request.Model.ServiceAttachmentModel,
        };

        #region response
        //var applicant = await userProfileRepository.GetUserNamesAsync(userContext.ProfileId.Value, cancellationToken);
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        result.FullNameAr = "";
        result.FullNameEn = "";
        return result;
        #endregion
    }

    private async Task<bool> IsExistingRequestAsync(
        MigrateConsumptiveCommand request,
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

    private async Task<Consumptive> CreateConsumptiveEntityAsync(
        MigrateConsumptiveCommand request,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var Consumptive = new Consumptive();
        mapper.Map(request.Model.ConsumptiveAttendance, Consumptive);
        mapper.Map(request.Model.ConsumptiveOwnerAndStaff, Consumptive);
        mapper.Map(request.Model.ConsumptiveClassificationAndTitle, Consumptive);
        mapper.Map(request.Model.ConsumptivePlace, Consumptive);
        mapper.Map(request.Model.ConsumptiveDate, Consumptive);
        mapper.Map(request.Model.ConsumptiveParticipantsData, Consumptive);
        mapper.Map(request.Model.TermsAndConditionsAgreement, Consumptive);

        Consumptive.ProcessInstanceId = Guid.NewGuid().ToString();
        Consumptive.RequestNumber = request.Model.RequestNumber;
        Consumptive.FKLinkedAccountId = linkedAccount.Id;
        Consumptive.CreationDate = request.Model.CreationDate;
        Consumptive.CreationUserId = user.Id;

        await ConsumptiveRepository.AddAsync(Consumptive);
        return Consumptive;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        MigrateConsumptiveCommand request,
        Consumptive Consumptive,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var inbox = await CreateNewInboxAsync(request, Consumptive, linkedAccount, user, cancellationToken);
        //inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
        //    new DirectLicenseIssueContract()
        //    {
        //        ApplicationInboxRequest = inbox,
        //        InternationalAttendeesNumber = 0,
        //        LocalAttendeesNumber = Consumptive.AttendeesNumber,
        //    },
        //    cancellationToken
        //);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        MigrateConsumptiveCommand request,
        Consumptive Consumptive,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            (int)ServiceType.Consumptive,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(Consumptive.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            Consumptive.FKLocationId,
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
            RequestNumber = Consumptive.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = request.Model.ConsumptiveClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Consumptive,
            IssueDateGregorian = request.Model.ConsumptiveDate.IssueDateGregorian,
            DueDateGregorian = request.Model.ConsumptiveDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.ConsumptivePlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.ConsumptivePlace.LocationDescription,
            FkCityId = request.Model.ConsumptivePlace.FKCityId,
            FkLocationId = request.Model.ConsumptivePlace.FKLocationId,
            FkRegionId = request.Model.ConsumptivePlace.FKRegionId,
            NameAr = request.Model.ConsumptiveClassificationAndTitle.NameAr,
            NameEn = request.Model.ConsumptiveClassificationAndTitle.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessId = (int)RequestProcessType.New,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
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
