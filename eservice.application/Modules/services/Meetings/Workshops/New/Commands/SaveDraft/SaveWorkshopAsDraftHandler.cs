using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.services.Meetings.Workshops.New.WriteModels;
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

namespace services.Modules.services.Meetings.Workshops.New.Commands.SaveDraft;

public sealed class SaveWorkshopAsDraftHandler(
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
) : IRequestHandler<SaveWorkshopAsDraftCommand>
{
    public async Task Handle(SaveWorkshopAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        CreateWorkshopModel? workshopModel = DeserializeWorkshopModel(request);

        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(workshopModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(workshopModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateWorkshopModel workshopModel,
        SaveWorkshopAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(workshopModel, draft, linkedAccount, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateWorkshopModel workshopModel,
        SaveWorkshopAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        draft.JsonValue = request.Model.JsonValue;
        applicantDraftRepository.Update(draft);

        var service = await GetServiceAsync(workshopModel, cancellationToken);
        var city = await GetCityAsync(workshopModel, cancellationToken);
        var location = await GetLocationAsync(workshopModel, cancellationToken);

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        inbox.ServiceNameAr = service?.NameAr;
        inbox.ServiceNameEn = service?.Name;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.ShortName = workshopModel.MeetingRequestDataModel?.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.FKServiceId = service.Id;
        inbox.IssueDateGregorian = workshopModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian;
        inbox.DueDateGregorian = workshopModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.NameAr = workshopModel.MeetingRequestDataModel?.NameAr;
        inbox.NameEn = workshopModel.MeetingRequestDataModel?.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FkLocationCategoryId = workshopModel.MeetingHostPlaceModel.FKLocationCategoryId;
        inbox.FkLocationId = workshopModel.MeetingHostPlaceModel.FKLocationId;
        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static CreateWorkshopModel DeserializeWorkshopModel(SaveWorkshopAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateWorkshopModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveWorkshopAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            FKLinkedAccountId = linkedAccount.Id,
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Workshop,
            RequestNumber = ServiceType.Workshop.GenerateRequestNumber(),
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateWorkshopModel workshopModel,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(workshopModel, cancellationToken);
        var city = await GetCityAsync(workshopModel, cancellationToken);
        var location = await GetLocationAsync(workshopModel, cancellationToken);

        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        return new ApplicationInboxRequest
        {
            ProcessInstanceId = Guid.NewGuid().ToString(),
            FkCompanyId = userContext.CompanyId.Value,
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            EntityTypeId = linkedAccount.EntityType.Id,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = workshopModel.MeetingRequestDataModel?.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = (int)ServiceType.Workshop,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Workshop,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            IssueDateGregorian = workshopModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian,
            DueDateGregorian = workshopModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = workshopModel.MeetingRequestDataModel?.NameAr,
            NameEn = workshopModel.MeetingRequestDataModel?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            ProcessId = process.Id,
            IssueDateHijri = workshopModel?.MeetingRequestCategoryAndAddressModel?.IssueDateHijri,
            DueDateHijri = workshopModel?.MeetingRequestCategoryAndAddressModel?.DueDateHijri,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(CreateWorkshopModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(x => x.Id == (int)ServiceType.Workshop, cancellationToken);
    }

    private async Task<LookUp> GetCityAsync(CreateWorkshopModel model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingHostPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateWorkshopModel model,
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
