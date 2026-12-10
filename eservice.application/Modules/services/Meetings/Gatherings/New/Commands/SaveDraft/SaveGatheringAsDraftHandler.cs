using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;
using ServiceEntity = core.Entities.Master.Service;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.SaveDraft;

public sealed class SaveGatheringAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<SaveGatheringAsDraftCommand>
{
    public async Task Handle(SaveGatheringAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var gatheringModel = DeserializeGatheringModel(request);

        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(gatheringModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(gatheringModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateGatheringModel gathering,
        SaveGatheringAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(gathering, draft, linkedAccount, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task HandleExistingDraftAsync(
        CreateGatheringModel gatheringModel,
        SaveGatheringAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Update draft
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        draft.JsonValue = request.Model.JsonValue;
        applicantDraftRepository.Update(draft);

        // Update inbox
        var service = await GetServiceAsync(gatheringModel, cancellationToken);
        var city = await GetCityAsync(gatheringModel, cancellationToken);
        var location = await GetLocationAsync(gatheringModel, cancellationToken);

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        inbox.ServiceNameAr = service?.NameAr;
        inbox.ServiceNameEn = service?.Name;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.ShortName = gatheringModel.MeetingRequestDataModel?.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.FKServiceId = service.Id;
        inbox.IssueDateGregorian = gatheringModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian;
        inbox.DueDateGregorian = gatheringModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.NameAr = gatheringModel.MeetingRequestDataModel?.NameAr;
        inbox.NameEn = gatheringModel.MeetingRequestDataModel?.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FkLocationCategoryId = gatheringModel.MeetingHostPlaceModel.FKLocationCategoryId;
        inbox.FkLocationId = gatheringModel.MeetingHostPlaceModel.FKLocationId;
        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static CreateGatheringModel DeserializeGatheringModel(SaveGatheringAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateGatheringModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveGatheringAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            FKLinkedAccountId = linkedAccount.Id,
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Gathering,
            RequestNumber = ServiceType.Gathering.GenerateRequestNumber(),
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateGatheringModel gatheringModel,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(gatheringModel, cancellationToken);
        var city = await GetCityAsync(gatheringModel, cancellationToken);
        var location = await GetLocationAsync(gatheringModel, cancellationToken);
        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);

        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        return new ApplicationInboxRequest
        {
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = gatheringModel.MeetingRequestDataModel?.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = (int)ServiceType.Gathering,
            IssueDateGregorian = gatheringModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian,
            DueDateGregorian = gatheringModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = gatheringModel.MeetingRequestDataModel?.NameAr,
            NameEn = gatheringModel.MeetingRequestDataModel?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,

            ProcessInstanceId = Guid.NewGuid().ToString(),
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,

            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Gathering,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            ProcessId = process.Id,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            IssueDateHijri = gatheringModel?.MeetingRequestCategoryAndAddressModel?.IssueDateHijri,
            DueDateHijri = gatheringModel?.MeetingRequestCategoryAndAddressModel?.DueDateHijri,
            FkLocationId = gatheringModel.MeetingHostPlaceModel.FKLocationId,
            FkLocationCategoryId = gatheringModel.MeetingHostPlaceModel.FKLocationCategoryId,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(CreateGatheringModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(x => x.Id == (int)ServiceType.Gathering, cancellationToken);
    }

    private async Task<LookUp> GetCityAsync(CreateGatheringModel model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingHostPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateGatheringModel model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.MeetingHostPlaceModel.FKLocationId,
            cancellationToken
        );
    }
    #endregion
}
