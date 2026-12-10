using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Summit.AccompanyingConsumptives;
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

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.SaveDraft;

public class SaveAccompanyingConsumptiveAsDraftHandler(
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
) : IRequestHandler<SaveAccompanyingConsumptiveAsDraftCommand>
{
    public async Task Handle(SaveAccompanyingConsumptiveAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await applicationRequestSharedService.GetLinkedAccountAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
        var AccompanyingConsumptiveModel = DeserializeAccompanyingConsumptiveModel(request);

        if (!request.Model.RequestNumber.HasValue())
        {
            await HandleNewDraftAsync(AccompanyingConsumptiveModel, request, linkedAccount, cancellationToken);
        }
        else
        {
            await HandleExistingDraftAsync(AccompanyingConsumptiveModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateAccompanyingConsumptiveModel AccompanyingConsumptiveModel,
        SaveAccompanyingConsumptiveAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Create draft using shared service
        var draft = await applicationRequestSharedService.CreateDraftAsync(
            jsonValue: request.Model.JsonValue,
            serviceType: ServiceType.AccompanyingConsumptive,
            linkedAccountId: linkedAccount.Id,
            requestNumberFactory: () => ServiceType.AccompanyingConsumptive.GenerateRequestNumber(),
            cancellationToken: cancellationToken
        );

        var inbox = await CreateApplicationInboxRequestAsync(
            AccompanyingConsumptiveModel,
            draft,
            linkedAccount,
            cancellationToken
        );

        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateAccompanyingConsumptiveModel AccompanyingConsumptiveModel,
        SaveAccompanyingConsumptiveAsDraftCommand request,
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
            AccompanyingConsumptiveModel.SummitClassificationAndTitle.FKServiceId,
            cancellationToken
        );
        if (AccompanyingConsumptiveModel.SummitPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                AccompanyingConsumptiveModel.SummitPlace.FKCityId,
                cancellationToken
            );
        }

        if (AccompanyingConsumptiveModel.SummitPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                AccompanyingConsumptiveModel.SummitPlace.FKLocationId,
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
        inbox.HostPlaceAr = location?.NameAr ?? AccompanyingConsumptiveModel.SummitPlace.LocationDescription;
        inbox.HostPlaceEn = location?.NameEn ?? AccompanyingConsumptiveModel.SummitPlace.LocationDescription;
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
        inbox.FkLocationCategoryId = AccompanyingConsumptiveModel.SummitPlace.FKLocationCategoryId;
        inbox.FkLocationId = AccompanyingConsumptiveModel.SummitPlace.FKLocationId;

        applicationInboxRequestRepository.Update(inbox);
    }

    private static CreateAccompanyingConsumptiveModel DeserializeAccompanyingConsumptiveModel(
        SaveAccompanyingConsumptiveAsDraftCommand request
    )
    {
        return request.Model.JsonValue.Deserialize<CreateAccompanyingConsumptiveModel>();
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateAccompanyingConsumptiveModel AccompanyingConsumptive,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            AccompanyingConsumptive.SummitClassificationAndTitle.FKServiceId,
            cancellationToken
        );

        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();
        if (AccompanyingConsumptive.SummitPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                AccompanyingConsumptive.SummitPlace.FKCityId,
                cancellationToken
            );
        }
        if (AccompanyingConsumptive.SummitPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                AccompanyingConsumptive.SummitPlace.FKLocationId,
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
            ShortName = AccompanyingConsumptive.SummitClassificationAndTitle?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = AccompanyingConsumptive.SummitClassificationAndTitle.FKServiceId,
            IssueDateGregorian = AccompanyingConsumptive.SummitDate?.IssueDateGregorian,
            DueDateGregorian = AccompanyingConsumptive.SummitDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = AccompanyingConsumptive.SummitClassificationAndTitle?.NameAr,
            NameEn = AccompanyingConsumptive.SummitClassificationAndTitle?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.AccompanyingConsumptive,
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
            FkLocationCategoryId = AccompanyingConsumptive.SummitPlace.FKLocationCategoryId,
            FkLocationId = AccompanyingConsumptive.SummitPlace.FKLocationId,
        };
    }
    #endregion
}
