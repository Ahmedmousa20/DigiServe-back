using AutoMapper;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Extensions;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;
using LectureTable = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace services.Modules.services.Meetings.Lectures.Modification.Commands.SaveDraft;

public sealed class SaveLectureModificationAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    ILectureRepository LectureRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper _mapper,
    IGenericRepository<LectureModification> genericRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ISubLookupRepository subLookupRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<SaveLectureModificationAsDraftCommand>
{
    public async Task Handle(SaveLectureModificationAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var LectureModificationModel = DeserializeLectureModificationModel(request);
        var Lecture = await GetLectureAsync(LectureModificationModel, cancellationToken);
        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(Lecture, LectureModificationModel, request, linkedAccount, cancellationToken);
        else
            await HandleExistingDraftAsync(
                Lecture,
                LectureModificationModel,
                request,
                linkedAccount,
                cancellationToken
            );

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods


    private async Task HandleNewDraftAsync(
        LectureTable Lecture,
        CreateLectureModificationModel LectureModel,
        SaveLectureModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            Lecture,
            LectureModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task HandleExistingDraftAsync(
        LectureTable Lecture,
        CreateLectureModificationModel LectureModificationModel,
        SaveLectureModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var process = await GetProcessAsync(cancellationToken);
        var location = await GetLocationAsync(LectureModificationModel, cancellationToken);
        var city = await GetCityAsync(LectureModificationModel, cancellationToken);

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
        inbox.ShortName ??= Lecture.ShortName;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;

        _mapper.Map(LectureModificationModel.MeetingRequestModificationPlaceModel, inbox);
        _mapper.Map(LectureModificationModel.MeetingRequestModificationDateModel, inbox);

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

    private static CreateLectureModificationModel DeserializeLectureModificationModel(
        SaveLectureModificationAsDraftCommand request
    )
    {
        return request.Model.JsonValue.Deserialize<CreateLectureModificationModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveLectureModificationAsDraftCommand request,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Lecture,
            RequestNumber = ServiceType.Lecture.GenerateRequestNumber(),
            FKLinkedAccountId = userContext.LinkedAccountId.Value,
        };

        await applicantDraftRepository.AddAsync(draft, cancellationToken);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        LectureTable Lecture,
        CreateLectureModificationModel request,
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
        inbox.FKServiceId = Lecture.FKServiceId;
        inbox.ProcessId = process.Id;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.ProcessNameEn = process.Name;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.Lecture,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.EntityAr ??= linkedAccount.EntityType.NameAr;
        inbox.EntityEn ??= linkedAccount.EntityType.Name;
        inbox.ShortName ??= Lecture.ShortName;
        inbox.ServiceNameAr = Lecture.Service.NameAr;
        inbox.ServiceNameEn = Lecture.Service.Name;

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

    private async Task<LectureTable> GetLectureAsync(
        CreateLectureModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await LectureRepository.GetByIdForSaveDraftAsync(model.FKParentId, cancellationToken);
    }

    private async Task<SubLookup> GetCityAsync(
        CreateLectureModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateLectureModificationModel model,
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
