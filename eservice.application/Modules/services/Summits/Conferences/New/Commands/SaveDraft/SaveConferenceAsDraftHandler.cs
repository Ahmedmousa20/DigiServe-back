using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Summit.Conferences;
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

namespace services.Modules.services.Summits.Conferences.New.Commands.SaveDraft;

public class SaveConferenceAsDraftHandler(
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
) : IRequestHandler<SaveConferenceAsDraftCommand>
{
    public async Task Handle(SaveConferenceAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await applicationRequestSharedService.GetLinkedAccountAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
        var conferenceModel = DeserializeCommercialModel(request);

        if (!request.Model.RequestNumber.HasValue())
        {
            await HandleNewDraftAsync(conferenceModel, request, linkedAccount, cancellationToken);
        }
        else
        {
            await HandleExistingDraftAsync(conferenceModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateConferenceModel conferenceModel,
        SaveConferenceAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        // Create draft using shared service
        var draft = await applicationRequestSharedService.CreateDraftAsync(
            jsonValue: request.Model.JsonValue,
            serviceType: ServiceType.Conference,
            linkedAccountId: linkedAccount.Id,
            requestNumberFactory: () => ServiceType.Conference.GenerateRequestNumber(),
            cancellationToken: cancellationToken
        );

        var inbox = await CreateApplicationInboxRequestAsync(conferenceModel, draft, linkedAccount, cancellationToken);

        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateConferenceModel conferenceModel,
        SaveConferenceAsDraftCommand request,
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
            conferenceModel.SummitClassificationAndTitle.FKServiceId,
            cancellationToken
        );
        if (conferenceModel.SummitPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                conferenceModel.SummitPlace.FKCityId,
                cancellationToken
            );
        }

        if (conferenceModel.SummitPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                conferenceModel.SummitPlace.FKLocationId,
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
        inbox.HostPlaceAr = location?.NameAr ?? conferenceModel.SummitPlace.LocationDescription;
        inbox.HostPlaceEn = location?.NameEn ?? conferenceModel.SummitPlace.LocationDescription;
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
        inbox.FkLocationCategoryId = conferenceModel.SummitPlace.FKLocationCategoryId;
        inbox.FkLocationId = conferenceModel.SummitPlace.FKLocationId;

        applicationInboxRequestRepository.Update(inbox);
    }

    private static CreateConferenceModel DeserializeCommercialModel(SaveConferenceAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateConferenceModel>();
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateConferenceModel conference,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationRequestSharedService.GetServiceAsync(
            conference.SummitClassificationAndTitle.FKServiceId,
            cancellationToken
        );

        var city = new LookUp();
        var location = new CapabilitiesHeadquarter();
        if (conference.SummitPlace.FKCityId is not null)
        {
            city = await applicationRequestSharedService.GetCityAsync(
                conference.SummitPlace.FKCityId,
                cancellationToken
            );
        }
        if (conference.SummitPlace.FKLocationId is not null)
        {
            location = await applicationRequestSharedService.GetLocationAsync(
                conference.SummitPlace.FKLocationId,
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
            ShortName = conference.SummitClassificationAndTitle?.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = conference.SummitClassificationAndTitle.FKServiceId,
            IssueDateGregorian = conference.SummitDate?.IssueDateGregorian,
            DueDateGregorian = conference.SummitDate?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = conference.SummitClassificationAndTitle?.NameAr,
            NameEn = conference.SummitClassificationAndTitle?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Conference,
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
            FkLocationCategoryId = conference.SummitPlace.FKLocationCategoryId,
            FkLocationId = conference.SummitPlace.FKLocationId,
        };
    }
    #endregion
}
