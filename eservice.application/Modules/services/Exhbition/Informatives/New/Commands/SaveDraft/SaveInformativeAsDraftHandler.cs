using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.services.Exhibition.Informatives;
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

namespace services.Modules.services.Exhbition.Informatives.New.Commands.SaveDraft;

public class SaveInformativeAsDraftHandler(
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
) : IRequestHandler<SaveInformativeAsDraftCommand>
{
    public async Task Handle(SaveInformativeAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var informativeModel = DeserializeInformativeModel(request);

        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(informativeModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(informativeModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        InformativeModel InformativeModel,
        SaveInformativeAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(InformativeModel, draft, linkedAccount, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        InformativeModel InformativeModel,
        SaveInformativeAsDraftCommand request,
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
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();

        var service = await applicationRequestSharedService.GetServiceAsync(
            InformativeModel.InformativeMainData.FKServiceId,
            cancellationToken
        );

        if (InformativeModel.InformativePlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                (int)InformativeModel.InformativePlace.FKCityId,
                cancellationToken
            );
        }
        if (InformativeModel.InformativePlace.FKCityId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                (int)InformativeModel.InformativePlace.FKLocationId,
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
        inbox.HostPlaceAr = location?.NameAr ?? InformativeModel.InformativePlace.LocationDescription;
        inbox.HostPlaceEn = location?.NameEn ?? InformativeModel.InformativePlace.LocationDescription;
        inbox.CityAr = city?.LookupAr ?? InformativeModel.InformativePlace.City;
        inbox.CityEn = city?.LookupAr ?? InformativeModel.InformativePlace.City;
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
        inbox.FkCompanyId = userContext.CompanyId!.Value;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;
        inbox.FkLocationCategoryId = InformativeModel.InformativePlace.FKLocationCategoryId;

        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            //userContext.LinkedAccountId!.Value,
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static InformativeModel DeserializeInformativeModel(SaveInformativeAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<InformativeModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveInformativeAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Informative,
            RequestNumber = ServiceType.Informative.GenerateRequestNumber(),
            FKLinkedAccountId = linkedAccount.Id,
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        InformativeModel informative,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();

        var service = await applicationRequestSharedService.GetServiceAsync(
            informative.InformativeMainData.FKServiceId,
            cancellationToken
        );

        if (informative.InformativePlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                (int)informative.InformativePlace.FKCityId,
                cancellationToken
            );
        }
        if (informative.InformativePlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                (int)informative.InformativePlace.FKLocationId,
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
            CityAr = city?.LookupAr ?? informative.InformativePlace.City,
            CityEn = city?.LookupEn ?? informative.InformativePlace.City,
            ShortName = informative.InformativeMainData?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = informative.InformativeMainData.FKServiceId,
            IssueDateGregorian = informative.InformativeDate?.IssueDateGregorian,
            DueDateGregorian = informative.InformativeDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = informative.InformativeMainData?.NameAr,
            NameEn = informative.InformativeMainData?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Informative,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            ProcessId = (int)ApplicationProcessType.New,
            FkCompanyId = userContext.CompanyId!.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ProcessInstanceId = Guid.NewGuid().ToString(),
            FkLocationCategoryId = informative.InformativePlace.FKLocationCategoryId,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(InformativeModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(
            x => x.Id == model.InformativeMainData.FKServiceId,
            cancellationToken
        );
    }

    private async Task<LookUp> GetCityAsync(InformativeModel model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.InformativePlace.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        InformativeModel model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.InformativePlace.FKLocationId,
            cancellationToken
        );
    }
    #endregion
}
