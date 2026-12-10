using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Extensions;
using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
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

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Migrate;

internal class MigrateCommercialHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Commercial> commercialRepository,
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
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard
) : IRequestHandler<MigrateCommercialCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        MigrateCommercialCommand request,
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
        var commercial = await CreateCommercialEntityAsync(request, linkedAccount, user, cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            commercial,
            linkedAccount,
            user,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        commercial.ProcessInstanceId = inbox.ProcessInstanceId;

        await unitOfWork.SaveChangesAsyncForServicesMigrate(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var model = new CreateCommercialModel
        {
            CommercialClassificationAndTitle = mapper.Map<CommercialClassificationAndTitleModel>(commercial),
            CommercialAttendance = mapper.Map<CommercialAttendanceModel>(commercial),
            CommercialDate = mapper.Map<CommercialDateModel>(commercial),
            CommercialOwnerAndStaff = mapper.Map<CommercialOwnerAndStaffModel>(commercial),
            CommercialPlace = mapper.Map<CommercialPlaceModel>(commercial),
            CommercialParticipantsData = mapper.Map<CommercialParticipantsDataModel>(commercial),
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
        MigrateCommercialCommand request,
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

    private async Task<Commercial> CreateCommercialEntityAsync(
        MigrateCommercialCommand request,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var commercial = new Commercial();
        mapper.Map(request.Model.CommercialAttendance, commercial);
        mapper.Map(request.Model.CommercialOwnerAndStaff, commercial);
        mapper.Map(request.Model.CommercialClassificationAndTitle, commercial);
        mapper.Map(request.Model.CommercialPlace, commercial);
        mapper.Map(request.Model.CommercialDate, commercial);
        mapper.Map(request.Model.CommercialParticipantsData, commercial);
        mapper.Map(request.Model.TermsAndConditionsAgreement, commercial);

        commercial.RequestNumber = request.Model.RequestNumber;
        commercial.FKLinkedAccountId = linkedAccount.Id;
        commercial.CreationDate = request.Model.CreationDate;
        commercial.CreationUserId = user.Id;

        #region set event is local or international
        var totalParticipants = commercial.InternationalParticipantsCount + commercial.LocalParticipantsCount;
        var totalAttendees = commercial.InternationalAttendeesNumber + commercial.LocalAttendeesNumber;
        if (
            commercial.InternationalParticipantsCount >= totalParticipants * 0.10
            || commercial.InternationalAttendeesNumber >= totalAttendees * 0.10
        )
        {
            commercial.IsLocalEvent = false;
        }
        else
        {
            commercial.IsLocalEvent = true;
        }
        #endregion


        await commercialRepository.AddAsync(commercial);
        return commercial;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        MigrateCommercialCommand request,
        Commercial Commercial,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var inbox = await CreateNewInboxAsync(request, Commercial, linkedAccount, user, cancellationToken);
        //inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
        //    new DirectLicenseIssueContract()
        //    {
        //        ApplicationInboxRequest = inbox,
        //        InternationalAttendeesNumber = Commercial.InternationalAttendeesNumber,
        //        LocalAttendeesNumber = Commercial.LocalAttendeesNumber,
        //    },
        //    cancellationToken
        //);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        MigrateCommercialCommand request,
        Commercial Commercial,
        LinkedAccount linkedAccount,
        UserProfile user,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            (int)ServiceType.Commercial,
            cancellationToken
        );
        var city = await applicationRequestSharedService.GetCityAsync(Commercial.FKCityId, cancellationToken);
        var location = await applicationRequestSharedService.GetLocationAsync(
            Commercial.FKLocationId,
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
            RequestNumber = Commercial.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = request.Model.CommercialClassificationAndTitle.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection,
            FKServiceId = (int)ServiceType.Commercial,
            IssueDateGregorian = request.Model.CommercialDate.IssueDateGregorian,
            DueDateGregorian = request.Model.CommercialDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.CommercialPlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.CommercialPlace.LocationDescription,
            FkCityId = request.Model.CommercialPlace.FKCityId,
            FkLocationId = request.Model.CommercialPlace.FKLocationId,
            FkRegionId = request.Model.CommercialPlace.FKRegionId,
            NameAr = request.Model.CommercialClassificationAndTitle.NameAr,
            NameEn = request.Model.CommercialClassificationAndTitle.NameEn,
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
