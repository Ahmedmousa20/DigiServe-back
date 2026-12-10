using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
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

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.SaveDraft;

public class SaveConsumptiveAsDraftHandler(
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
    IApplicationRequestSharedService applicationRequestSharedService,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<SaveConsumptiveAsDraftCommand>
{
    public async Task Handle(SaveConsumptiveAsDraftCommand request, CancellationToken cancellationToken)
    {
        // The CP/CT number is allocated inside this transaction (see NextInTransactionAsync).
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await applicationRequestSharedService.GetLinkedAccountAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
        var ConsumptiveModel = DeserializeConsumptiveModel(request);

        if (!request.Model.RequestNumber.HasValue())
        {
            await HandleNewDraftAsync(ConsumptiveModel, request, linkedAccount, cancellationToken);
        }
        else
        {
            await HandleExistingDraftAsync(ConsumptiveModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    #region Private Methods

    /// <summary>
    /// Gives the draft a CP/CT number matching its current location category, keeping the one it holds when the prefix
    /// still matches. When the location switches between permanent and temporary the old number is released; the
    /// in-transaction allocator reuses it if it was the last number of its prefix.
    /// </summary>
    private async Task AssignApplicationNumberAsync(
        ApplicationInboxRequest inbox,
        int? locationCategoryId,
        CancellationToken cancellationToken
    )
    {
        var locationCategory = (LocationCategory?)locationCategoryId;
        var prefix = ServiceType.Consumptive.GetPrefix(ApplicationProcessType.New, locationCategory);
        if (inbox.ApplicationNumber?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true)
            return;

        inbox.ApplicationNumber = await applicationNumberService.NextInTransactionAsync(
            ServiceType.Consumptive,
            ApplicationProcessType.New,
            locationCategory,
            cancellationToken: cancellationToken
        );
    }

    private async Task HandleNewDraftAsync(
        CreateConsumptiveModel ConsumptiveModel,
        SaveConsumptiveAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Create draft using shared service
        var draft = await applicationRequestSharedService.CreateDraftAsync(
            jsonValue: request.Model.JsonValue,
            serviceType: ServiceType.Consumptive,
            linkedAccountId: linkedAccount.Id,
            requestNumberFactory: () => ServiceType.Consumptive.GenerateRequestNumber(),
            cancellationToken: cancellationToken
        );

        var inbox = await CreateApplicationInboxRequestAsync(ConsumptiveModel, draft, linkedAccount, cancellationToken);
        await AssignApplicationNumberAsync(
            inbox,
            ConsumptiveModel.ConsumptivePlace.FKLocationCategoryId,
            cancellationToken
        );

        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateConsumptiveModel ConsumptiveModel,
        SaveConsumptiveAsDraftCommand request,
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
        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();

        var service = await applicationRequestSharedService.GetServiceAsync(
            ConsumptiveModel.ConsumptiveClassificationAndTitle.FKServiceId,
            cancellationToken
        );
        if (ConsumptiveModel.ConsumptivePlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                ConsumptiveModel.ConsumptivePlace.FKCityId,
                cancellationToken
            );
        }

        if (ConsumptiveModel.ConsumptivePlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                ConsumptiveModel.ConsumptivePlace.FKLocationId,
                cancellationToken
            );
        }

        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.Draft,
            cancellationToken
        );
        inbox.HostPlaceAr = location?.NameAr ?? ConsumptiveModel.ConsumptivePlace.LocationDescription;
        inbox.HostPlaceEn = location?.NameEn ?? ConsumptiveModel.ConsumptivePlace.LocationDescription;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.ProcessId = (int)ApplicationProcessType.New;
        inbox.FKServiceId = service.Id;
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.ProcessNameEn = process.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkLocationCategoryId = ConsumptiveModel.ConsumptivePlace.FKLocationCategoryId;
        await AssignApplicationNumberAsync(
            inbox,
            ConsumptiveModel.ConsumptivePlace.FKLocationCategoryId,
            cancellationToken
        );

        applicationInboxRequestRepository.Update(inbox);
    }

    private static CreateConsumptiveModel DeserializeConsumptiveModel(SaveConsumptiveAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateConsumptiveModel>();
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateConsumptiveModel Consumptive,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            Consumptive.ConsumptiveClassificationAndTitle.FKServiceId,
            cancellationToken
        );

        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();
        if (Consumptive.ConsumptivePlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                Consumptive.ConsumptivePlace.FKCityId,
                cancellationToken
            );
        }
        if (Consumptive.ConsumptivePlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                Consumptive.ConsumptivePlace.FKLocationId,
                cancellationToken
            );
        }

        var process = await applicationRequestSharedService.GetEnumAsync(
            (int)ApplicationProcessType.New,
            cancellationToken
        );
        var status = await applicationRequestSharedService.GetStatusAsync(
            (int)ApplicationRequestStatus.Draft,
            cancellationToken
        );

        return new ApplicationInboxRequest
        {
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = Consumptive.ConsumptiveClassificationAndTitle?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = Consumptive.ConsumptiveClassificationAndTitle.FKServiceId,
            IssueDateGregorian = Consumptive.ConsumptiveDate?.IssueDateGregorian,
            DueDateGregorian = Consumptive.ConsumptiveDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = Consumptive.ConsumptiveClassificationAndTitle?.NameAr,
            NameEn = Consumptive.ConsumptiveClassificationAndTitle?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            // Set by AssignApplicationNumberAsync ("CT" when the location category is still empty).
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            FkCompanyId = userContext.CompanyId!.Value,
            ProcessId = (int)ApplicationProcessType.New,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            EntityTypeId = linkedAccount.EntityType.Id,
            FkLocationCategoryId = Consumptive.ConsumptivePlace.FKLocationCategoryId,
        };
    }
    #endregion
}
