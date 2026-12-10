using AutoMapper;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Extensions;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.SaveDraft;

public sealed class SaveWorkshopModificationAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    IWorkshopRepository workshopRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper _mapper,
    IGenericRepository<WorkshopModification> genericRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ISubLookupRepository subLookupRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<SaveWorkshopModificationAsDraftCommand>
{
    public async Task Handle(SaveWorkshopModificationAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var workshopModificationModel = DeserializeWorkshopModificationModel(request);
        var workshop = await GetWorkShopAsync(workshopModificationModel, cancellationToken);
        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(workshop, workshopModificationModel, request, linkedAccount, cancellationToken);
        else
            await HandleExistingDraftAsync(
                workshop,
                workshopModificationModel,
                request,
                linkedAccount,
                cancellationToken
            );

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods


    private async Task HandleNewDraftAsync(
        Workshop workshop,
        CreateWorkshopModificationModel workshopModel,
        SaveWorkshopModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            workshop,
            workshopModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task HandleExistingDraftAsync(
        Workshop workshop,
        CreateWorkshopModificationModel workshopModificationModel,
        SaveWorkshopModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var process = await GetProcessAsync(cancellationToken);
        var location = await GetLocationAsync(workshopModificationModel, cancellationToken);
        var city = await GetCityAsync(workshopModificationModel, cancellationToken);

        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        draft.JsonValue = request.Model.JsonValue;

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        inbox.EntityAr ??= linkedAccount.EntityType.NameAr;
        inbox.EntityEn ??= linkedAccount.EntityType.Name;
        inbox.ShortName ??= workshop.ShortName;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;

        _mapper.Map(workshopModificationModel.MeetingRequestModificationPlaceModel, inbox);
        _mapper.Map(workshopModificationModel.MeetingRequestModificationDateModel, inbox);

        applicantDraftRepository.Update(draft);
        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static CreateWorkshopModificationModel DeserializeWorkshopModificationModel(
        SaveWorkshopModificationAsDraftCommand request
    )
    {
        return request.Model.JsonValue.Deserialize<CreateWorkshopModificationModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveWorkshopModificationAsDraftCommand request,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Workshop,
            RequestNumber = ServiceType.Workshop.GenerateRequestNumber(),
            FKLinkedAccountId = userContext.LinkedAccountId.Value,
        };

        await applicantDraftRepository.AddAsync(draft, cancellationToken);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        Workshop workshop,
        CreateWorkshopModificationModel request,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var status = await GetStatusAsync(cancellationToken);
        var process = await GetProcessAsync(cancellationToken);
        var location = await GetLocationAsync(request, cancellationToken);
        var city = await GetCityAsync(request, cancellationToken);
        var inbox = _mapper.Map<ApplicationInboxRequest>(request);
        inbox.RequestNumber = draft.RequestNumber;
        inbox.FKServiceId = workshop.FKServiceId;
        inbox.ProcessId = process.Id;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.ProcessNameEn = process.Name;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.Workshop,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.EntityAr ??= linkedAccount.EntityType.NameAr;
        inbox.EntityEn ??= linkedAccount.EntityType.Name;
        inbox.ShortName ??= workshop.ShortName;
        inbox.ServiceNameAr = workshop.Service.NameAr;
        inbox.ServiceNameEn = workshop.Service.Name;
        inbox.FkCompanyId = userContext.CompanyId.Value;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;

        _mapper.Map(request.MeetingRequestModificationPlaceModel, inbox);
        _mapper.Map(request.MeetingRequestModificationDateModel, inbox);
        return inbox;
    }

    private async Task<Status?> GetStatusAsync(CancellationToken cancellationToken)
    {
        return await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
    }

    private async Task<EnumValue?> GetProcessAsync(CancellationToken cancellationToken)
    {
        return await enumValueRepository.GetByIdAsync((int)ApplicationProcessType.Modification, cancellationToken);
    }

    private async Task<Workshop> GetWorkShopAsync(
        CreateWorkshopModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await workshopRepository.GetByIdForSaveDraftAsync(model.FKParentId, cancellationToken);
    }

    private async Task<SubLookup> GetCityAsync(
        CreateWorkshopModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateWorkshopModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKLocationId,
            cancellationToken
        );
    }
    #endregion
}
