using AutoMapper;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Extensions;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.SaveDraft;

public sealed class SaveGatheringModificationAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGatheringRepository gatheringRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper _mapper,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ISubLookupRepository subLookupRepository
) : IRequestHandler<SaveGatheringModificationAsDraftCommand>
{
    public async Task Handle(SaveGatheringModificationAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var gatheringModificationModel = DeserializeGatheringModificationModel(request);
        var gathering = await GetGatheringAsync(gatheringModificationModel, cancellationToken);
        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(gathering, gatheringModificationModel, request, linkedAccount, cancellationToken);
        else
            await HandleExistingDraftAsync(
                gathering,
                gatheringModificationModel,
                request,
                linkedAccount,
                cancellationToken
            );

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods


    private async Task HandleNewDraftAsync(
        Gathering gathering,
        CreateGatheringModificationModel gatheringModel,
        SaveGatheringModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            gathering,
            gatheringModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task HandleExistingDraftAsync(
        Gathering gathering,
        CreateGatheringModificationModel gatheringModificationModel,
        SaveGatheringModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var process = await GetProcessAsync(cancellationToken);
        var location = await GetLocationAsync(gatheringModificationModel, cancellationToken);
        var city = await GetCityAsync(gatheringModificationModel, cancellationToken);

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
        inbox.ShortName ??= gathering.ShortName;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;

        _mapper.Map(gatheringModificationModel.MeetingRequestModificationPlaceModel, inbox);
        _mapper.Map(gatheringModificationModel.MeetingRequestModificationDateModel, inbox);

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

    private static CreateGatheringModificationModel DeserializeGatheringModificationModel(
        SaveGatheringModificationAsDraftCommand request
    )
    {
        return request.Model.JsonValue.Deserialize<CreateGatheringModificationModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveGatheringModificationAsDraftCommand request,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Gathering,
            RequestNumber = ServiceType.Gathering.GenerateRequestNumber(),
            FKLinkedAccountId = userContext.LinkedAccountId.Value,
        };

        await applicantDraftRepository.AddAsync(draft, cancellationToken);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        Gathering gathering,
        CreateGatheringModificationModel request,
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
        inbox.FKServiceId = gathering.FKServiceId;
        inbox.ProcessId = process.Id;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.ProcessNameEn = process.Name;
        inbox.ApplicationNumber = Guid.NewGuid().ToString();
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.EntityAr ??= linkedAccount.EntityType.NameAr;
        inbox.EntityEn ??= linkedAccount.EntityType.Name;
        inbox.ShortName ??= gathering.ShortName;
        inbox.ServiceNameAr = gathering.Service.NameAr;
        inbox.ServiceNameEn = gathering.Service.Name;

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

    private async Task<Gathering> GetGatheringAsync(
        CreateGatheringModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await gatheringRepository.GetByIdForSaveDraftAsync(model.FkParentId, cancellationToken);
    }

    private async Task<SubLookup> GetCityAsync(
        CreateGatheringModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateGatheringModificationModel model,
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
