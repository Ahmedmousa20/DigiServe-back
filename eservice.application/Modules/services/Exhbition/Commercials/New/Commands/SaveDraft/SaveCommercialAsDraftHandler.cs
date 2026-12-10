using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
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

namespace services.Modules.services.Exhbition.Commercials.New.Commands.SaveDraft;

public class SaveCommercialAsDraftHandler(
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
) : IRequestHandler<SaveCommercialAsDraftCommand>
{
    public async Task Handle(SaveCommercialAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await applicationRequestSharedService.GetLinkedAccountAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
        var CommercialModel = DeserializeCommercialModel(request);

        if (!request.Model.RequestNumber.HasValue())
        {
            await HandleNewDraftAsync(CommercialModel, request, linkedAccount, cancellationToken);
        }
        else
        {
            await HandleExistingDraftAsync(CommercialModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateCommercialModel CommercialModel,
        SaveCommercialAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Create draft using shared service
        var draft = await applicationRequestSharedService.CreateDraftAsync(
            jsonValue: request.Model.JsonValue,
            serviceType: ServiceType.Commercial,
            linkedAccountId: linkedAccount.Id,
            requestNumberFactory: () => ServiceType.Commercial.GenerateRequestNumber(),
            cancellationToken: cancellationToken
        );

        var inbox = await CreateApplicationInboxRequestAsync(CommercialModel, draft, linkedAccount, cancellationToken);

        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateCommercialModel CommercialModel,
        SaveCommercialAsDraftCommand request,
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
            CommercialModel.CommercialClassificationAndTitle.FKServiceId,
            cancellationToken
        );
        if (CommercialModel.CommercialPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                CommercialModel.CommercialPlace.FKCityId,
                cancellationToken
            );
        }

        if (CommercialModel.CommercialPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                CommercialModel.CommercialPlace.FKLocationId,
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
        inbox.HostPlaceAr = location?.NameAr ?? CommercialModel.CommercialPlace.LocationDescription;
        inbox.HostPlaceEn = location?.NameEn ?? CommercialModel.CommercialPlace.LocationDescription;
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
        inbox.FkLocationCategoryId = CommercialModel.CommercialPlace.FKLocationCategoryId;

        applicationInboxRequestRepository.Update(inbox);
    }

    private static CreateCommercialModel DeserializeCommercialModel(SaveCommercialAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateCommercialModel>();
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateCommercialModel Commercial,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            Commercial.CommercialClassificationAndTitle.FKServiceId,
            cancellationToken
        );

        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();
        if (Commercial.CommercialPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                Commercial.CommercialPlace.FKCityId,
                cancellationToken
            );
        }
        if (Commercial.CommercialPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                Commercial.CommercialPlace.FKLocationId,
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
            ShortName = Commercial.CommercialClassificationAndTitle?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = Commercial.CommercialClassificationAndTitle.FKServiceId,
            IssueDateGregorian = Commercial.CommercialDate?.IssueDateGregorian,
            DueDateGregorian = Commercial.CommercialDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = Commercial.CommercialClassificationAndTitle?.NameAr,
            NameEn = Commercial.CommercialClassificationAndTitle?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Commercial,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            FkCompanyId = userContext.CompanyId!.Value,
            ProcessId = (int)ApplicationProcessType.New,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            EntityTypeId = linkedAccount.EntityType.Id,
            FkLocationCategoryId = Commercial.CommercialPlace.FKLocationCategoryId,
        };
    }
    #endregion
}
