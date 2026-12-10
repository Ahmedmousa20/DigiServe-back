using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Extensions;
using core.Models.services.Meetings.Lectures.New.WriteModels;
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

namespace services.Modules.services.Meetings.Lectures.New.Commands.SaveDraft;

public sealed class SaveLectureAsDraftHandler(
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
) : IRequestHandler<SaveLectureAsDraftCommand>
{
    public async Task Handle(SaveLectureAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var LectureModel = DeserializeLectureModel(request);

        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(LectureModel, request, linkedAccount, cancellationToken);
        else
        {
            await HandleExistingDraftAsync(LectureModel, request, linkedAccount, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods

    private async Task HandleNewDraftAsync(
        CreateLectureModel LectureModel,
        SaveLectureAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, linkedAccount, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(LectureModel, draft, linkedAccount, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox);
    }

    private async Task HandleExistingDraftAsync(
        CreateLectureModel LectureModel,
        SaveLectureAsDraftCommand request,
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

        var service = await GetServiceAsync(LectureModel, cancellationToken);
        var city = await GetCityAsync(LectureModel, cancellationToken);
        var location = await GetLocationAsync(LectureModel, cancellationToken);

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        inbox.ServiceNameAr = service?.NameAr;
        inbox.ServiceNameEn = service?.Name;
        inbox.CityAr = city?.LookupAr;
        inbox.CityEn = city?.LookupEn;
        inbox.ShortName = LectureModel.MeetingRequestDataModel?.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.Draft;
        inbox.FKServiceId = service.Id;
        inbox.IssueDateGregorian = LectureModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian;
        inbox.DueDateGregorian = LectureModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian;
        inbox.HostPlaceAr = location?.NameAr;
        inbox.HostPlaceEn = location?.NameEn;
        inbox.NameAr = LectureModel.MeetingRequestDataModel?.NameAr;
        inbox.NameEn = LectureModel.MeetingRequestDataModel?.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.FkLocationCategoryId = LectureModel.MeetingHostPlaceModel.FKLocationCategoryId;
        inbox.FkLocationId = LectureModel.MeetingHostPlaceModel.FKLocationId;
        applicationInboxRequestRepository.Update(inbox);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private static CreateLectureModel DeserializeLectureModel(SaveLectureAsDraftCommand request)
    {
        return request.Model.JsonValue.Deserialize<CreateLectureModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveLectureAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            FKLinkedAccountId = linkedAccount.Id,
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Lecture,
            RequestNumber = ServiceType.Lecture.GenerateRequestNumber(),
        };

        await applicantDraftRepository.AddAsync(draft);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        CreateLectureModel LectureModel,
        ApplicantDraft draft,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await GetServiceAsync(LectureModel, cancellationToken);
        var city = await GetCityAsync(LectureModel, cancellationToken);
        var location = await GetLocationAsync(LectureModel, cancellationToken);

        var process = await enumValueRepository.GetByIdAsync((int)RequestProcessType.New, cancellationToken);
        var status = await statusRepository.GetByIdAsync((int)ApplicationRequestStatus.Draft, cancellationToken);
        return new ApplicationInboxRequest
        {
            ProcessInstanceId = Guid.NewGuid().ToString(),
            FkCompanyId = userContext.CompanyId.Value,
            ServiceNameAr = service?.NameAr,
            EntityTypeId = linkedAccount.EntityType.Id,
            ServiceNameEn = service?.Name,
            RequestNumber = draft.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = LectureModel.MeetingRequestDataModel?.ShortName,
            FKStatusId = (int)ApplicationRequestStatus.Draft,
            FKServiceId = (int)ServiceType.Lecture,
            ApplicationNumber = await applicationNumberService.NextAsync(
                ServiceType.Lecture,
                ApplicationProcessType.New,
                cancellationToken: cancellationToken
            ),
            IssueDateGregorian = LectureModel.MeetingRequestCategoryAndAddressModel?.IssueDateGregorian,
            DueDateGregorian = LectureModel.MeetingRequestCategoryAndAddressModel?.DueDateGregorian,
            HostPlaceAr = location?.NameAr,
            HostPlaceEn = location?.NameEn,
            NameAr = LectureModel.MeetingRequestDataModel?.NameAr,
            NameEn = LectureModel.MeetingRequestDataModel?.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessNameEn = process.Name,
            ProcessNameAr = process.NameAr,
            StatusNameAr = status.NameAr,
            StatusNameEn = status.Name,
            ProcessId = process.Id,
            IssueDateHijri = LectureModel?.MeetingRequestCategoryAndAddressModel?.IssueDateHijri,
            DueDateHijri = LectureModel?.MeetingRequestCategoryAndAddressModel?.DueDateHijri,
            FkLocationCategoryId = LectureModel.MeetingHostPlaceModel.FKLocationCategoryId,
            FkLocationId = LectureModel.MeetingHostPlaceModel.FKLocationId,
        };
    }

    private async Task<ServiceEntity> GetServiceAsync(CreateLectureModel model, CancellationToken cancellationToken)
    {
        return await serviceRepository.FindByConditionAsync(x => x.Id == (int)ServiceType.Lecture, cancellationToken);
    }

    private async Task<LookUp> GetCityAsync(CreateLectureModel model, CancellationToken cancellationToken)
    {
        return await lookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingHostPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateLectureModel model,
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
