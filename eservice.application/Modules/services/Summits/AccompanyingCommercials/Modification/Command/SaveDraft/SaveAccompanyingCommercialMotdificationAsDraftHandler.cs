using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Exhibition.Commercials;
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
using Newtonsoft.Json;
using static core.Enum.Enum;
using ServiceEntity = core.Entities.Master.Service;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.SaveDraft;

public class SaveCommercialMotdificationAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IStatusRepository statusRepository,
    IGenericRepository<EnumValue> enumRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<SaveAccompanyingCommercialMotdificationAsDraftCommand>
{
    public async Task Handle(
        SaveAccompanyingCommercialMotdificationAsDraftCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var CommercialModel = DeserializeDraft(request);
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (!draft.HasValue())
            await HandleNewDraftAsync(CommercialModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(CommercialModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        FlatCommercialDraft CommercialModificationModel,
        SaveAccompanyingCommercialMotdificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            CommercialModificationModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        FlatCommercialDraft CommercialModificationModel,
        SaveAccompanyingCommercialMotdificationAsDraftCommand request,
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
        var service = await GetServiceAsync(CommercialModificationModel, cancellationToken);
        var city = await GetCityAsync(CommercialModificationModel, cancellationToken);
        var location = await GetLocationAsync(CommercialModificationModel, cancellationToken);

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        inbox.ServiceNameAr = service?.NameAr;
        inbox.ServiceNameEn = service?.Name;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.FKServiceId = service.Id;
        inbox.IssueDateGregorian = CommercialModificationModel
            .CommercialModification
            ?.CommercialDate
            ?.IssueDateGregorian;
        inbox.DueDateGregorian = CommercialModificationModel.CommercialModification?.CommercialDate?.DueDateGregorian;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.NameAr = service?.NameAr;
        inbox.NameEn = service?.Name;
        inbox.ProcessId = (int)ApplicationProcessType.Modification;
        inbox.ApplicationNumber = Guid.NewGuid().ToString();
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FkCompanyId = userContext.CompanyId.Value!;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;

        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            //userContext.LinkedAccountId!.Value,
            59,
            cancellationToken
        );
    }

    private static FlatCommercialDraft DeserializeDraft(SaveAccompanyingCommercialMotdificationAsDraftCommand request)
    {
        return JsonConvert.DeserializeObject<FlatCommercialDraft>(request.Model.JsonValue);
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveAccompanyingCommercialMotdificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Commercial,
            RequestNumber = Guid.NewGuid().ToString(),
            FKLinkedAccountId = linkedAccount.Id,
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        FlatCommercialDraft CommercialModification,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(CommercialModification, cancellationToken);
        var city = await GetCityAsync(CommercialModification, cancellationToken);
        var location = await GetLocationAsync(CommercialModification, cancellationToken);

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        return new ApplicationInboxRequest
        {
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = (int)CommercialModification?.CommercialModification?.FKServiceId!,
            IssueDateGregorian = CommercialModification.CommercialModification?.CommercialDate?.IssueDateGregorian,
            DueDateGregorian = CommercialModification.CommercialModification?.CommercialDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = CommercialModification?.CommercialModification?.NameAr,
            NameEn = CommercialModification?.CommercialModification?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = Guid.NewGuid().ToString(),
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            EntityTypeId = linkedAccount.EntityType.Id,

            FkCompanyId = userContext.CompanyId.Value!,
            ProcessId = (int)ApplicationProcessType.New,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(FlatCommercialDraft model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(
            x => x.Id == model.CommercialModification.FKServiceId,
            cancellationToken
        );
    }

    private async Task<LookUp> GetCityAsync(FlatCommercialDraft model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.CommercialModification.CommercialModificationPlace.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        FlatCommercialDraft model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.CommercialModification.CommercialModificationPlace.FKLocationId,
            cancellationToken
        );
    }

    #endregion
}
