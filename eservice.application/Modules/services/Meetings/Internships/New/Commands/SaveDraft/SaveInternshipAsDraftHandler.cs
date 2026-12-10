using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.Services.Meetings.Internships.New.WriteModels;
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
using static core.Enum.Enum;
using ServiceEntity = core.Entities.Master.Service;

namespace services.Modules.services.Meetings.Internships.New.Commands.SaveDraft;

public sealed class SaveInternshipAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<SaveInternshipAsDraftCommand>
{
    public async Task Handle(SaveInternshipAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var internshipModel = DeserializeInternshipModel(request);

        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(internshipModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(internshipModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateInternshipModel internshipModel,
        SaveInternshipAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(internshipModel, draft, linkedAccount, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task HandleExistingDraftAsync(
        CreateInternshipModel internshipModel,
        SaveInternshipAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        draft.JsonValue = request.Model.JsonValue;
        applicantDraftRepository.Update(draft);

        var service = await GetServiceAsync(internshipModel, cancellationToken);
        var city = await GetCityAsync(internshipModel, cancellationToken);
        var location = await GetLocationAsync(internshipModel, cancellationToken);

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        inbox.ServiceNameAr = service?.NameAr;
        inbox.ServiceNameEn = service?.Name;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.ShortName = internshipModel.MeetingRequestDataModel?.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.FKServiceId = service.Id;
        inbox.IssueDateGregorian = internshipModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian;
        inbox.DueDateGregorian = internshipModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.NameAr = internshipModel.MeetingRequestDataModel?.NameAr;
        inbox.NameEn = internshipModel.MeetingRequestDataModel?.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FkLocationCategoryId = internshipModel.MeetingHostPlaceModel.FKLocationCategoryId;
        inbox.FkLocationId = internshipModel.MeetingHostPlaceModel.FKLocationId;

        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static CreateInternshipModel DeserializeInternshipModel(SaveInternshipAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateInternshipModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveInternshipAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            FKLinkedAccountId = linkedAccount.Id,
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Internship,
            RequestNumber = ServiceType.Internship.GenerateRequestNumber(),
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateInternshipModel internshipModel,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(internshipModel, cancellationToken);
        var city = await GetCityAsync(internshipModel, cancellationToken);
        var location = await GetLocationAsync(internshipModel, cancellationToken);

        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        return new ApplicationInboxRequest
        {
            ProcessInstanceId = Guid.NewGuid().ToString(),
            FkCompanyId = userContext.CompanyId.Value,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameAr = service?.NameAr,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = internshipModel.MeetingRequestDataModel?.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = (int)ServiceType.Internship,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Internship,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            IssueDateGregorian = internshipModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian,
            DueDateGregorian = internshipModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = internshipModel.MeetingRequestDataModel?.NameAr,
            NameEn = internshipModel.MeetingRequestDataModel?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            ProcessId = process.Id,
            IssueDateHijri = internshipModel?.MeetingRequestCategoryAndAddressModel?.IssueDateHijri,
            DueDateHijri = internshipModel?.MeetingRequestCategoryAndAddressModel?.DueDateHijri,
            FkLocationCategoryId = internshipModel.MeetingHostPlaceModel.FKLocationCategoryId,
            FkLocationId = internshipModel.MeetingHostPlaceModel.FKLocationId,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(CreateInternshipModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(
            x => x.Id == (int)ServiceType.Internship,
            cancellationToken
        );
    }

    private async Task<LookUp> GetCityAsync(CreateInternshipModel model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingHostPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateInternshipModel model,
        CancellationToken cancellationToken
    )
    {
        return await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == model.MeetingHostPlaceModel.FKLocationId,
            cancellationToken
        );
    }
    #endregion
}
