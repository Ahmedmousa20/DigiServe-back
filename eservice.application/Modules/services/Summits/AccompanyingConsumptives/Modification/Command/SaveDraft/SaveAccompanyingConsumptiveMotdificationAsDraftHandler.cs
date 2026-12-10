using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Exhibition.Consumptives.New;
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

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.SaveDraft;

public class SaveConsumptiveMotdificationAsDraftHandler(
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
) : IRequestHandler<SaveAccompanyingConsumptiveMotdificationAsDraftCommand>
{
    public async Task Handle(
        SaveAccompanyingConsumptiveMotdificationAsDraftCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var ConsumptiveModel = DeserializeDraft(request);
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (!draft.HasValue())
            await HandleNewDraftAsync(ConsumptiveModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(ConsumptiveModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        FlatConsumptiveDraft ConsumptiveModificationModel,
        SaveAccompanyingConsumptiveMotdificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            ConsumptiveModificationModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        FlatConsumptiveDraft ConsumptiveModificationModel,
        SaveAccompanyingConsumptiveMotdificationAsDraftCommand request,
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
        var service = await GetServiceAsync(ConsumptiveModificationModel, cancellationToken);
        var city = await GetCityAsync(ConsumptiveModificationModel, cancellationToken);
        var location = await GetLocationAsync(ConsumptiveModificationModel, cancellationToken);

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
        inbox.IssueDateGregorian = ConsumptiveModificationModel
            .ConsumptiveModification
            ?.ConsumptiveDate
            ?.IssueDateGregorian;
        inbox.DueDateGregorian = ConsumptiveModificationModel
            .ConsumptiveModification
            ?.ConsumptiveDate
            ?.DueDateGregorian;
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

    private static FlatConsumptiveDraft DeserializeDraft(SaveAccompanyingConsumptiveMotdificationAsDraftCommand request)
    {
        return JsonConvert.DeserializeObject<FlatConsumptiveDraft>(request.Model.JsonValue);
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveAccompanyingConsumptiveMotdificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.AccompanyingConsumptive,
            RequestNumber = Guid.NewGuid().ToString(),
            FKLinkedAccountId = linkedAccount.Id,
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        FlatConsumptiveDraft ConsumptiveModification,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(ConsumptiveModification, cancellationToken);
        var city = await GetCityAsync(ConsumptiveModification, cancellationToken);
        var location = await GetLocationAsync(ConsumptiveModification, cancellationToken);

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
            FKServiceId = (int)ConsumptiveModification?.ConsumptiveModification?.FKServiceId!,
            IssueDateGregorian = ConsumptiveModification.ConsumptiveModification?.ConsumptiveDate?.IssueDateGregorian,
            DueDateGregorian = ConsumptiveModification.ConsumptiveModification?.ConsumptiveDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = ConsumptiveModification?.ConsumptiveModification?.NameAr,
            NameEn = ConsumptiveModification?.ConsumptiveModification?.NameEn,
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

    private async Task<ServiceEntity> GetServiceAsync(FlatConsumptiveDraft model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(
            x => x.Id == model.ConsumptiveModification.FKServiceId,
            cancellationToken
        );
    }

    private async Task<LookUp> GetCityAsync(FlatConsumptiveDraft model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.ConsumptiveModification.ConsumptiveModificationPlace.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        FlatConsumptiveDraft model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.ConsumptiveModification.ConsumptiveModificationPlace.FKLocationId,
            cancellationToken
        );
    }

    #endregion
}
