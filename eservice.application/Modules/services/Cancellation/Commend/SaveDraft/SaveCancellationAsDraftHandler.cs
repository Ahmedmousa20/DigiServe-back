using core.Entities.Accounts;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Cancellation.WriteModels;
using Core.Entities.Admin.Setting;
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

namespace services.Modules.services.Cancellation.Commend.SaveDraft;


public class SaveCancellationAsDraftHandler(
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
) : IRequestHandler<SaveCancellationAsDraftCommand>
{
    public async Task Handle(SaveCancellationAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var cancellationeModel = DeserializeDraft(request);

        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(cancellationeModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(cancellationeModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateCancellationModel CreateCancellationModel,
        SaveCancellationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            CreateCancellationModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateCancellationModel informativeModificationModel,
        SaveCancellationAsDraftCommand request,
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
        //var city = await GetCityAsync(informativeModificationModel, cancellationToken);
        //var location = await GetLocationAsync(informativeModificationModel, cancellationToken);

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Cancellation);
        inbox.ServiceNameAr = service?.NameAr;
        inbox.ServiceNameEn = service?.Name;
        //inbox.CityAr = city?.LookupAr;
        //inbox.CityEn = city?.LookupEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.FKServiceId = service.Id;
        //inbox.IssueDate = informativeModificationModel.InformativeModificationModel?.informativeDateModel?.IssueDate;
        //inbox.DueDate = informativeModificationModel.InformativeModificationModel?.informativeDateModel?.DueDate;
        //inbox.HostPlaceAr = location?.NameAr;
        //inbox.HostPlaceEn = location?.NameEn;
        inbox.NameAr = service?.NameAr;
        inbox.NameEn = service?.Name;
        inbox.ProcessId = (int)ApplicationProcessType.Cancellation;
        inbox.ApplicationNumber = Guid.NewGuid().ToString();
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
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

    private static CreateCancellationModel DeserializeDraft(SaveCancellationAsDraftCommand request)
    {
        return JsonConvert.DeserializeObject<CreateCancellationModel>(request.Model.JsonValue);
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveCancellationAsDraftCommand request,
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
        CreateCancellationModel CreateCancellationModel,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(CreateCancellationModel, cancellationToken);
        //var city = await GetCityAsync(CreateCancellationModel, cancellationToken);
        //var location = await GetLocationAsync(CreateCancellationModel, cancellationToken);

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        return new ApplicationInboxRequest
        {
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            //CityAr = city?.LookupAr,
            //CityEn = city?.LookupEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = (int)CreateCancellationModel?.CancellationGeneralDataModel?.FKServiceId!,
            //IssueDate = CreateCancellationModel.InformativeModificationModel?.informativeDateModel?.IssueDate,
            //DueDate = informativeModification.InformativeModificationModel?.informativeDateModel?.DueDate,
            //HostPlaceAr = location?.NameAr,
            //HostPlaceEn = location?.NameEn,
            NameAr = CreateCancellationModel?.CancellationGeneralDataModel?.NameAr,
            NameEn = CreateCancellationModel?.CancellationGeneralDataModel?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = Guid.NewGuid().ToString(),
            ProcessInstanceId = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            ProcessId = (int)ApplicationProcessType.New,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(CreateCancellationModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(x => x.Id == model.CancellationGeneralDataModel.FKServiceId, cancellationToken);
    }

    //private async Task<LookUp> GetCityAsync(CreateCancellationModel model, CancellationToken cancellationToken)
    //{
    //    return await lookupRepository.FindByConditionAsync(
    //        x => x.Id == model.CancellationGeneralDataModel.FKCityId,
    //        cancellationToken
    //    );
    //}

    //private async Task<CapabilitiesHeadquarter> GetLocationAsync(
    //    CreateCancellationModel model,
    //    CancellationToken cancellationToken
    //)
    //{
    //    return await capabilitiesHeadquarterRepository.FindByConditionAsync(
    //        x => x.Id == model.CancellationGeneralDataModel.FKLocationId,
    //        cancellationToken
    //    );
    //}

    #endregion
}
