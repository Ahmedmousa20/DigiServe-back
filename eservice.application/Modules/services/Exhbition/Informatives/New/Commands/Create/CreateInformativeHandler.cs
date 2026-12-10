using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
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
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Contracts;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Create;

public class CreateInformativeHandler(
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
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IMediator mediator,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateInformativeCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateInformativeCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var informative = await CreateInformativeEntityAsync(request, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            informative,
            linkedAccount,
            cancellationToken
        );

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            inbox.RequestNumber
        );

        informative.ProcessInstanceId = Guid.NewGuid().ToString();
        await StartWorkflowAsync(inbox, informative, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);


        #region services calender
        await CreateServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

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
        return result;
        #endregion
    }

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        Informative informative,
        CancellationToken cancellationToken = default
    )
    {
        var isNeedCivilDefenseBeforeLicenseIssued =
            informative.FKLocationCategoryId.HasValue
            && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                informative.FKLocationCategoryId.Value,
                cancellationToken
            );
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                isgovenmental,
                nameof(ServiceType.Informative),
                RequestProcessType.New,
                isNeedCivilDefenseBeforeLicenseIssued: isNeedCivilDefenseBeforeLicenseIssued
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
        informative.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Informative> CreateInformativeEntityAsync(
        CreateInformativeCommand request,
        LinkedAccount linkedAccount,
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
        informative.RequestNumber = ServiceType.Informative.GenerateRequestNumber();
        informative.FKLinkedAccountId = linkedAccount.Id;
        informative.ProcessInstanceId = Guid.NewGuid().ToString();

        await informativeRepository.AddAsync(informative);

        return informative;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateInformativeCommand request,
        Informative informative,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var existing = await applicationRequestSharedService.IsExistingRequestAsync(
            request.Model.RequestNumber,
            cancellationToken
        );
        if (existing)
        {
            await applicationRequestSharedService.RemoveDraftIfExistsAsync(
                request.Model.RequestNumber,
                cancellationToken
            );
            if (request.Model.RequestNumber is not null)
            {
                informative.RequestNumber = request.Model.RequestNumber;
                informativeRepository.Update(informative);
            }

            return await UpdateExistingInboxAsync(request, informative, cancellationToken);
        }

        var inbox = await CreateNewInboxAsync(request, informative, linkedAccount, cancellationToken);
        inbox = await applicationInboxRequestCreationPolicyGuard.ResolveRequestStatusAsync(
            new DirectLicenseIssueContract()
            {
                ApplicationInboxRequest = inbox,
                InternationalAttendeesNumber = informative.InternationalAttendeesNumber,
                LocalAttendeesNumber = informative.LocalAttendeesNumber,
            },
            cancellationToken
        );
        return inbox;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateInformativeCommand request,
        Informative informative,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );
        var service = await applicationRequestSharedService.GetServiceAsync(informative.FKServiceId, cancellationToken);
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

        inbox.ShortName = informative.NameEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)RequestProcessType.New;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.CityAr = city?.LookupAr ?? request.Model.InformativePlace.City;
        inbox.CityEn = city?.LookupAr ?? request.Model.InformativePlace.City;
        inbox.FKServiceId = service.Id;
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkCompanyId = userContext.CompanyId!.Value;
        inbox.IssueDateHijri = request.Model.InformativeDate.IssueDateHijri;
        inbox.DueDateHijri = request.Model.InformativeDate.DueDateHijri;
        inbox.IssueDateGregorian = request.Model.InformativeDate.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.InformativeDate.DueDateGregorian;
        inbox.FkCityId = informative.FKCityId;
        inbox.FkRegionId = informative.FKRegionId;
        // null for a temporary location (GetLocationAsync returns an empty entity with Id 0 then)
        inbox.FkLocationId = informative.FKLocationId;
        inbox.FkLocationCategoryId = request.Model.InformativePlace.FKLocationCategoryId;
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;
        

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateInformativeCommand request,
        Informative informative,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(informative.FKServiceId, cancellationToken);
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
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Informative,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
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
            FkCompanyId = userContext.CompanyId!.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            FkLinkedAccountId = userContext.LinkedAccountId.Value,
            FkLocationCategoryId = request.Model.InformativePlace.FKLocationCategoryId,
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }

    private void MapFromModelUrlsToServiceAttachment(
        ServiceAttachmentModel serviceAttachmentModel,
        string requestNumber
    )
    {
        if (serviceAttachmentModel.Urls is not null)
        {
            var attachments = new List<ServiceAttachment>();

            //mapper.Map(serviceAttachmentModel, InformativeAttachments);
            //mapper.Map(model, InformativeAttachments);
            //serviceAttachmentRepository.AddRangeAsync(InformativeAttachments);

            foreach (var url in serviceAttachmentModel.Urls)
            {
                var attachment = new ServiceAttachment();
                attachment.AttachmentUrl = url;
                attachment.RequestNumber = requestNumber;

                attachments.Add(attachment);
            }

            serviceAttachmentRepository.AddRangeAsync(attachments);
        }
    }

    /// <summary>
    /// انشاء مستندات روزنامة البوابة الإلكترونية للطلب في حالة موافقة مقدم الطلب على الإضافة للروزنامة
    /// </summary>
    private async Task CreateServicesCalenderAsync(
        CreateInformativeCommand request,
        ApplicationInboxRequest inbox,
        CancellationToken cancellationToken
    )
    {
        var terms = request.Model.TermsAndConditionsAgreement;

        if (
            terms?.AddedToElectronicPortalCalendar != true
            || terms.CalenderDocs is null
            || terms.CalenderDocs.Count == 0
        )
            return;

        await mediator.Send(
            new CreateServicesCalenderCommand(
                new CreateServicesCalenderModel
                {
                    FkRequestId = inbox.Id,
                    RequestNumber = inbox.RequestNumber,
                    Docs = terms.CalenderDocs,
                    CalenderDeclaration = terms.CalenderDeclaration,
                }
            ),
            cancellationToken
        );
    }
}
