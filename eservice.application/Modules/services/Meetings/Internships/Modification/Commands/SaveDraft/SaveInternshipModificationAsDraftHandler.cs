using AutoMapper;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Extensions;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.SaveDraft;

public sealed class SaveInternshipModificationAsDraftHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IServiceRepository serviceRepository,
    ILookupRepository lookupRepository,
    IInternshipRepository internshipRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper _mapper,
    IGenericRepository<InternshipModification> genericRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ISubLookupRepository subLookupRepository,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<SaveInternshipModificationAsDraftCommand>
{
    public async Task Handle(SaveInternshipModificationAsDraftCommand request, CancellationToken cancellationToken)
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var internshipModificationModel = DeserializeInternshipModificationModel(request);
        var internship = await GetInternshipAsync(internshipModificationModel, cancellationToken);
        if (!request.Model.RequestNumber.HasValue())
            await HandleNewDraftAsync(
                internship,
                internshipModificationModel,
                request,
                linkedAccount,
                cancellationToken
            );
        else
            await HandleExistingDraftAsync(
                internship,
                internshipModificationModel,
                request,
                linkedAccount,
                cancellationToken
            );

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #region Private Methods


    private async Task HandleNewDraftAsync(
        Internship internship,
        CreateInternshipModificationModel internshipModel,
        SaveInternshipModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var draft = await CreateApplicantDraftAsync(request, cancellationToken);
        var inbox = await CreateApplicationInboxRequestAsync(
            internship,
            internshipModel,
            draft,
            linkedAccount,
            cancellationToken
        );
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
    }

    private async Task HandleExistingDraftAsync(
        Internship internship,
        CreateInternshipModificationModel internshipModificationModel,
        SaveInternshipModificationAsDraftCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var process = await GetProcessAsync(cancellationToken);
        var location = await GetLocationAsync(internshipModificationModel, cancellationToken);
        var city = await GetCityAsync(internshipModificationModel, cancellationToken);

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
        inbox.ShortName ??= internship.ShortName;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;

        _mapper.Map(internshipModificationModel.MeetingRequestModificationPlaceModel, inbox);
        _mapper.Map(internshipModificationModel.MeetingRequestModificationDateModel, inbox);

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

    private static CreateInternshipModificationModel DeserializeInternshipModificationModel(
        SaveInternshipModificationAsDraftCommand request
    )
    {
        return request.Model.JsonValue.Deserialize<CreateInternshipModificationModel>();
    }

    private async Task<ApplicantDraft> CreateApplicantDraftAsync(
        SaveInternshipModificationAsDraftCommand request,
        CancellationToken cancellationToken
    )
    {
        var draft = new ApplicantDraft
        {
            JsonValue = request.Model.JsonValue,
            ServiceType = ServiceType.Internship,
            RequestNumber = ServiceType.Internship.GenerateRequestNumber(),
            FKLinkedAccountId = userContext.LinkedAccountId.Value,
        };

        await applicantDraftRepository.AddAsync(draft, cancellationToken);
        return draft;
    }

    private async Task<ApplicationInboxRequest> CreateApplicationInboxRequestAsync(
        Internship internship,
        CreateInternshipModificationModel request,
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
        inbox.FKServiceId = internship.FKServiceId;
        inbox.ProcessId = process.Id;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.ProcessNameAr = process.NameAr;
        inbox.ProcessNameEn = process.Name;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            ServiceType.Internship,
            ApplicationProcessType.Modification,
            cancellationToken: cancellationToken
        );
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.EntityAr ??= linkedAccount.EntityType.NameAr;
        inbox.EntityEn ??= linkedAccount.EntityType.Name;
        inbox.ShortName ??= internship.ShortName;
        inbox.ServiceNameAr = internship.Service.NameAr;
        inbox.ServiceNameEn = internship.Service.Name;
        inbox.FkCompanyId = userContext.CompanyId.Value;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;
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

    private async Task<core.Entities.Services.Meetings.Internships.New.Internship> GetInternshipAsync(
        CreateInternshipModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await internshipRepository.GetByIdForSaveDraftAsync(model.FKParentId, cancellationToken);
    }

    private async Task<SubLookup> GetCityAsync(
        CreateInternshipModificationModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(
            x => x.Id == model.MeetingRequestModificationPlaceModel.FKCityId,
            cancellationToken
        );
    }

    private async Task<CapabilitiesHeadquarter> GetLocationAsync(
        CreateInternshipModificationModel model,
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
