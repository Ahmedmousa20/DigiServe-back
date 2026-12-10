using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Summit.AccompanyingCommercial.New;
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

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.SaveDraft;

public class SaveAccompanyingCommercialAsDraftHandler(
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
) : IRequestHandler<SaveAccompanyingCommercialAsDraftCommand>
{
    public async Task Handle(SaveAccompanyingCommercialAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await applicationRequestSharedService.GetLinkedAccountAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
        var AccompanyingCommercialModel = DeserializeAccompanyingCommercialModel(request);

        if (!request.Model.RequestNumber.HasValue())
        {
            await HandleNewDraftAsync(AccompanyingCommercialModel, request, linkedAccount, cancellationToken);
        }
        else
        {
            await HandleExistingDraftAsync(AccompanyingCommercialModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateAccompanyingCommercialModel AccompanyingCommercialModel,
        SaveAccompanyingCommercialAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Create draft using shared service
        var draft = await applicationRequestSharedService.CreateDraftAsync(
            jsonValue: request.Model.JsonValue,
            serviceType: ServiceType.AccompanyingCommercial,
            linkedAccountId: linkedAccount.Id,
            requestNumberFactory: () => ServiceType.AccompanyingCommercial.GenerateRequestNumber(),
            cancellationToken: cancellationToken
        );

        var inbox = await CreateApplicationInboxRequestAsync(
            AccompanyingCommercialModel,
            draft,
            linkedAccount,
            cancellationToken
        );

        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateAccompanyingCommercialModel AccompanyingCommercialModel,
        SaveAccompanyingCommercialAsDraftCommand request,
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
            AccompanyingCommercialModel.SummitClassificationAndTitle.FKServiceId,
            cancellationToken
        );
        if (AccompanyingCommercialModel.SummitPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                AccompanyingCommercialModel.SummitPlace.FKCityId,
                cancellationToken
            );
        }

        if (AccompanyingCommercialModel.SummitPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                AccompanyingCommercialModel.SummitPlace.FKLocationId,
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
        inbox.HostPlaceAr = location?.NameAr ?? AccompanyingCommercialModel.SummitPlace.LocationDescription;
        inbox.HostPlaceEn = location?.NameEn ?? AccompanyingCommercialModel.SummitPlace.LocationDescription;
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
        inbox.FkLocationCategoryId = AccompanyingCommercialModel.SummitPlace.FKLocationCategoryId;
        inbox.FkLocationId = AccompanyingCommercialModel.SummitPlace.FKLocationId;

        applicationInboxRequestRepository.Update(inbox);
    }

    private static CreateAccompanyingCommercialModel DeserializeAccompanyingCommercialModel(
        SaveAccompanyingCommercialAsDraftCommand request
    )
    {
        return request.Model.JsonValue.Deserialize<CreateAccompanyingCommercialModel>();
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateAccompanyingCommercialModel AccompanyingCommercial,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            AccompanyingCommercial.SummitClassificationAndTitle.FKServiceId,
            cancellationToken
        );

        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();
        if (AccompanyingCommercial.SummitPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                AccompanyingCommercial.SummitPlace.FKCityId,
                cancellationToken
            );
        }
        if (AccompanyingCommercial.SummitPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                AccompanyingCommercial.SummitPlace.FKLocationId,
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
            ShortName = AccompanyingCommercial.SummitClassificationAndTitle?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = AccompanyingCommercial.SummitClassificationAndTitle.FKServiceId,
            IssueDateGregorian = AccompanyingCommercial.SummitDate?.IssueDateGregorian,
            DueDateGregorian = AccompanyingCommercial.SummitDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = AccompanyingCommercial.SummitClassificationAndTitle?.NameAr,
            NameEn = AccompanyingCommercial.SummitClassificationAndTitle?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.AccompanyingCommercial,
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
            FkLocationCategoryId = AccompanyingCommercial.SummitPlace.FKLocationCategoryId,
            FkLocationId = AccompanyingCommercial.SummitPlace.FKLocationId,
        };
    }
    #endregion
}
