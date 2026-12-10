using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Exhibition.Informatives;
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

namespace services.Modules.services.Exhbition.InformativeModification.Command.SaveDraft;

public class SaveInformativeMotdificationAsDraftHandler(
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
) : IRequestHandler<SaveInformativeMotdificationAsDraftCommand>
{
    public async Task Handle(SaveInformativeMotdificationAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var informativeModel = DeserializeDraft(request);
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        if (!draft.HasValue())
            await HandleNewDraftAsync(informativeModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(informativeModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        FlatInformativeDraft informativeModificationModel,
        SaveInformativeMotdificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            informativeModificationModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        FlatInformativeDraft informativeModificationModel,
        SaveInformativeMotdificationAsDraftCommand request,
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
        var service = await GetServiceAsync(informativeModificationModel, cancellationToken);
        var city = await GetCityAsync(informativeModificationModel, cancellationToken);
        var location = await GetLocationAsync(informativeModificationModel, cancellationToken);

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
        inbox.IssueDateGregorian = informativeModificationModel
            .InformativeModificationModel
            ?.informativeDateModel
            ?.IssueDateGregorian;
        inbox.DueDateGregorian = informativeModificationModel
            .InformativeModificationModel
            ?.informativeDateModel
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

    private static FlatInformativeDraft DeserializeDraft(SaveInformativeMotdificationAsDraftCommand request)
    {
        return JsonConvert.DeserializeObject<FlatInformativeDraft>(request.Model.JsonValue);
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveInformativeMotdificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Informative,
            RequestNumber = Guid.NewGuid().ToString(),
            FKLinkedAccountId = linkedAccount.Id,
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        FlatInformativeDraft informativeModification,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(informativeModification, cancellationToken);
        var city = await GetCityAsync(informativeModification, cancellationToken);
        var location = await GetLocationAsync(informativeModification, cancellationToken);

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
            FKServiceId = (int)informativeModification?.InformativeModificationModel?.FKServiceId!,
            IssueDateGregorian = informativeModification
                .InformativeModificationModel
                ?.informativeDateModel
                ?.IssueDateGregorian,
            DueDateGregorian = informativeModification
                .InformativeModificationModel
                ?.informativeDateModel
                ?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = informativeModification?.InformativeModificationModel?.NameAr,
            NameEn = informativeModification?.InformativeModificationModel?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = Guid.NewGuid().ToString(),
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            FkCompanyId = userContext.CompanyId.Value!,
            ProcessId = (int)ApplicationProcessType.New,
            EntityTypeId = linkedAccount.EntityType.Id,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(FlatInformativeDraft model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(
            x => x.Id == model.InformativeModificationModel.FKServiceId,
            cancellationToken
        );
    }

    private async Task<LookUp> GetCityAsync(FlatInformativeDraft model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.InformativeModificationModel.informativePlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        FlatInformativeDraft model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.InformativeModificationModel.informativePlaceModel.FKLocationId,
            cancellationToken
        );
    }

    #endregion
}
