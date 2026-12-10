using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Exhibition.Awarenesses;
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
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;
using ServiceEntity = core.Entities.Master.Service;

namespace services.Modules.services.Exhbition.Awarenesses.Commands.SaveDraft;

public class SaveAwarenessAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IStatusRepository statusRepository,
    IGenericRepository<EnumValue> enumRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IApplicationRequestSharedService applicationRequestSharedService
) : IRequestHandler<SaveAwarenessAsDraftCommand>
{
    public async Task Handle(SaveAwarenessAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var awarenessModel = DeserializeAwarenessModel(request);

        if (!request.Model.RequestNumber.HasValue())
        {
            await HandleNewDraftAsync(awarenessModel, request, linkedAccount, cancellationToken);
        }
        else
        {
            await HandleExistingDraftAsync(awarenessModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateAwarenessModel awarenessModel,
        SaveAwarenessAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Create draft using shared service
        var draft = await applicationRequestSharedService.CreateDraftAsync(
            jsonValue: request.Model.JsonValue,
            serviceType: ServiceType.Awareness,
            linkedAccountId: linkedAccount.Id,
            requestNumberFactory: () => ServiceType.Awareness.GenerateRequestNumber(),
            cancellationToken: cancellationToken
        );

        var inbox = await CreateApplicationInboxRequestAsync(awarenessModel, draft, linkedAccount, cancellationToken);

        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateAwarenessModel awarenessModel,
        SaveAwarenessAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Update draft using shared service
        await applicationRequestSharedService.UpdateDraftAsync(
            requestNumber: request.Model.RequestNumber,
            jsonValue: request.Model.JsonValue,
            cancellationToken: cancellationToken
        );

        // Get inbox using shared service
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        if (inbox is null)
            throw new InvalidOperationException(
                $"ApplicationInboxRequest not found for RequestNumber '{request.Model.RequestNumber}'"
            );

        var service = await GetServiceAsync(awarenessModel, cancellationToken);
        var city = await GetCityAsync(awarenessModel, cancellationToken);
        var location = await GetLocationAsync(awarenessModel, cancellationToken);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.New);

        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.ProcessId = (int)ApplicationProcessType.New;
        inbox.FKServiceId = service.Id;
        inbox.ApplicationNumber = Guid.NewGuid().ToString();
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;

        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static CreateAwarenessModel DeserializeAwarenessModel(SaveAwarenessAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateAwarenessModel>();
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateAwarenessModel awareness,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(awareness, cancellationToken);
        var city = await GetCityAsync(awareness, cancellationToken);
        var location = await GetLocationAsync(awareness, cancellationToken);
        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.New);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);

        return new ApplicationInboxRequest
        {
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = awareness.AwarenessMainData?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = awareness.FKServiceId,
            IssueDateGregorian = awareness.AwarenessDate?.IssueDateGregorian,
            DueDateGregorian = awareness.AwarenessDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = awareness.AwarenessMainData?.NameAr,
            NameEn = awareness.AwarenessMainData?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = Guid.NewGuid().ToString(),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            ProcessId = (int)ApplicationProcessType.New,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(CreateAwarenessModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(x => x.Id == model.FKServiceId, cancellationToken);
    }

    private async Task<LookUp> GetCityAsync(CreateAwarenessModel model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.AwarenessPlace.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateAwarenessModel model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.AwarenessPlace.FKLocationId,
            cancellationToken
        );
    }
    #endregion
}
