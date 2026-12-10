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

namespace services.Modules.services.Summits.Seminars.Modification.Command.SaveDraft;

public class SaveSeminarMotdificationAsDraftHandler(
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
) : IRequestHandler<SaveSeminarMotdificationAsDraftCommand>
{
    public async Task Handle(SaveSeminarMotdificationAsDraftCommand request, CancellationToken cancellationToken)
    {
        //var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        //var SeminarModel = DeserializeDraft(request);
        //var draft = await applicantDraftRepository.FindByConditionAsync(
        //    x => x.RequestNumber == request.Model.RequestNumber,
        //    cancellationToken
        //);
        //if (!draft.HasValue())
        //    await HandleNewDraftAsync(SeminarModel, request, linkedAccount, cancellationToken);
        //else
        //{
        //    await HandleExistingDraftAsync(SeminarModel, request, linkedAccount, cancellationToken);
        //}

        //await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    //#region Private Methods

    //private async Task HandleNewDraftAsync(
    //    FlatSeminarDraft SeminarModificationModel,
    //    SaveAccompanyingSeminarMotdificationAsDraftCommand request,
    //    LinkedAccount linkedAccount,
    //    CancellationToken cancellationToken
    //)
    //{
    //    var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
    //    var inbox = await CreateApplicationInboxRequestAsync(
    //        SeminarModificationModel,
    //        draft,
    //        linkedAccount,
    //        cancellationToken
    //    );
    //    await applicationInboxRequestRepository.AddAsync(inbox);
    //}

    //private async Task HandleExistingDraftAsync(
    //    FlatSeminarDraft SeminarModificationModel,
    //    SaveAccompanyingSeminarMotdificationAsDraftCommand request,
    //    LinkedAccount linkedAccount,
    //    CancellationToken cancellationToken
    //)
    //{
    //    // Update draft
    //    var draft = await applicantDraftRepository.FindByConditionAsync(
    //        x => x.RequestNumber == request.Model.RequestNumber,
    //        cancellationToken
    //    );

    //    draft.JsonValue = request.Model.JsonValue;
    //    applicantDraftRepository.Update(draft);

    //    // Update inbox
    //    var service = await GetServiceAsync(SeminarModificationModel, cancellationToken);
    //    var city = await GetCityAsync(SeminarModificationModel, cancellationToken);
    //    var location = await GetLocationAsync(SeminarModificationModel, cancellationToken);

    //    var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
    //        x => x.RequestNumber == request.Model.RequestNumber,
    //        cancellationToken
    //    );
    //    var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
    //    var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
    //    inbox.ServiceNameAr = service?.NameAr;
    //    inbox.ServiceNameEn = service?.Name;
    //    inbox.CityAr = city?.LookupAr;
    //    inbox.CityEn = city?.LookupEn;
    //    inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
    //    inbox.FKServiceId = service.Id;
    //    inbox.IssueDateGregorian = SeminarModificationModel
    //        .SeminarModification
    //        ?.SeminarDate
    //        ?.IssueDateGregorian;
    //    inbox.DueDateGregorian = SeminarModificationModel.SeminarModification?.SeminarDate?.DueDateGregorian;
    //    inbox.HostPlaceAr = location?.NameAr;
    //    inbox.HostPlaceEn = location?.NameEn;
    //    inbox.NameAr = service?.NameAr;
    //    inbox.NameEn = service?.Name;
    //    inbox.ProcessId = (int)ApplicationProcessType.Modification;
    //    inbox.ApplicationNumber = Guid.NewGuid().ToString();
    //    inbox.ProcessInstanceId = Guid.NewGuid().ToString();
    //    inbox.ProcessNameEn = process.Name;
    //    inbox.ProcessNameAr = process.NameAr;
    //    inbox.StatusNameAr = status.NameAr;
    //    inbox.StatusNameEn = status.Name;
    //    inbox.EntityAr = linkedAccount.EntityType.NameAr;
    //    inbox.EntityEn = linkedAccount.EntityType.Name;
    //    inbox.FkCompanyId = userContext.CompanyId.Value!;
    //    inbox.EntityTypeId = linkedAccount.EntityType.Id;

    //    applicationInboxRequestRepository.Update(inbox);
    //}

    //private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    //{
    //    return await linkedAccountRepository.GetWithEntityByIdAsync(
    //        //userContext.LinkedAccountId!.Value,
    //        59,
    //        cancellationToken
    //    );
    //}

    //private static FlatSeminarDraft DeserializeDraft(SaveAccompanyingSeminarMotdificationAsDraftCommand request)
    //{
    //    return JsonConvert.DeserializeObject<FlatSeminarDraft>(request.Model.JsonValue);
    //}

    //private async Task<ApplicantDraft> CreateApplicantDraftAsync(
    //    SaveAccompanyingSeminarMotdificationAsDraftCommand request,
    //    LinkedAccount linkedAccount,
    //    CancellationToken cancellationToken
    //)
    //{
    //    var draft = new ApplicantDraft
    //    {
    //        JsonValue = request.Model.JsonValue,
    //        ServiceType = ServiceType.Seminar,
    //        RequestNumber = Guid.NewGuid().ToString(),
    //        FKLinkedAccountId = linkedAccount.Id,
    //    };

    //    await applicantDraftRepository.AddAsync(draft);
    //    return draft;
    //}

    //private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
    //    FlatSeminarDraft SeminarModification,
    //    ApplicantDraft draft,
    //    LinkedAccount linkedAccount,
    //    CancellationToken cancellationToken
    //)
    //{
    //    var service = await GetServiceAsync(SeminarModification, cancellationToken);
    //    var city = await GetCityAsync(SeminarModification, cancellationToken);
    //    var location = await GetLocationAsync(SeminarModification, cancellationToken);

    //    var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);
    //    var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
    //    return new ApplicationInboxRequest
    //    {
    //        ServiceNameAr = service?.NameAr,
    //        ServiceNameEn = service?.Name,
    //        RequestNumber = draft.RequestNumber,
    //        CityAr = city?.LookupAr,
    //        CityEn = city?.LookupEn,
    //        FKStatusId = (int)ApplicationRequestStatus.Draft,
    //        FKServiceId = (int)SeminarModification?.SeminarModification?.FKServiceId!,
    //        IssueDateGregorian = SeminarModification.SeminarModification?.SeminarDate?.IssueDateGregorian,
    //        DueDateGregorian = SeminarModification.SeminarModification?.SeminarDate?.DueDateGregorian,
    //        HostPlaceAr = location?.NameAr,
    //        HostPlaceEn = location?.NameEn,
    //        NameAr = SeminarModification?.SeminarModification?.NameAr,
    //        NameEn = SeminarModification?.SeminarModification?.NameEn,
    //        EntityAr = linkedAccount.EntityType.NameAr,
    //        EntityEn = linkedAccount.EntityType.Name,
    //        ApplicationNumber = Guid.NewGuid().ToString(),
    //        ProcessInstanceId = Guid.NewGuid().ToString(),
    //        ProcessNameEn = process.Name,
    //        ProcessNameAr = process.NameAr,
    //        StatusNameAr = status.NameAr,
    //        StatusNameEn = status.Name,
    //        EntityTypeId = linkedAccount.EntityType.Id,

    //        FkCompanyId = userContext.CompanyId.Value!,
    //        ProcessId = (int)ApplicationProcessType.New,
    //    };
    //}

    //private async Task<ServiceEntity> GetServiceAsync(FlatSeminarDraft model, CancellationToken cancellationToken)
    //{
    //    return await serviceRepository.FindByConditionAsync(
    //        x => x.Id == model.SeminarModification.FKServiceId,
    //        cancellationToken
    //    );
    //}

    //private async Task<LookUp> GetCityAsync(FlatSeminarDraft model, CancellationToken cancellationToken)
    //{
    //    return await lookupRepository.FindByConditionAsync(
    //        x => x.Id == model.SeminarModification.SeminarModificationPlace.FKCityId,
    //        cancellationToken
    //    );
    //}

    //private async Task<CapabilitiesHeadquarter> GetLocationAsync(
    //    FlatSeminarDraft model,
    //    CancellationToken cancellationToken
    //)
    //{
    //    return await capabilitiesHeadquarterRepository.FindByConditionAsync(
    //        x => x.Id == model.SeminarModification.SeminarModificationPlace.FKLocationId,
    //        cancellationToken
    //    );
    //}

    //#endregion
}
