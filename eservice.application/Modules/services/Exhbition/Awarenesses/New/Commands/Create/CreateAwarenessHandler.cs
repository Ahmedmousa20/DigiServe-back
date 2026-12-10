using AutoMapper;
using core.Entities.Accounts;
using core.Entities.services;
using core.Entities.Services.Exhibition.Awarenesses.New;
using core.Extensions;
using core.Models.Services.Exhibition.Awarenesses;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Exhbition.Awarenesses.New.Commands.Create;

public class CreateAwarenessHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Awareness> awarenessRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IWorkflowService workflowService,
    IApplicationRequestSharedService applicationRequestSharedService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard
) : IRequestHandler<CreateAwarenessCommand, CreateAwarenessModel>
{
    public async Task<CreateAwarenessModel> Handle(CreateAwarenessCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var awareness = await CreateAwarenessEntityAsync(request, linkedAccount, cancellationToken);

        ApplicationInboxRequest inbox = await HandleApplicationInboxAsync(
            request,
            awareness,
            linkedAccount,
            cancellationToken
        );

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        var isgovenmental = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                inbox.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                inbox.RequestNumber,
                userContext.UserId.Value,
                isgovenmental,
                nameof(ServiceType.Awareness),
                RequestProcessType.New
            )
        );

        return mapper.Map<CreateAwarenessModel>(awareness);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Awareness> CreateAwarenessEntityAsync(
        CreateAwarenessCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var awareness = new Awareness();
        mapper.Map(request.Model.AwarenessAttendance, awareness);
        mapper.Map(request.Model.AwarenessEventManager, awareness);
        mapper.Map(request.Model.AwarenessMainData, awareness);
        mapper.Map(request.Model.AwarenessPlace, awareness);
        mapper.Map(request.Model.AwarenessDate, awareness);

        awareness.RequestNumber = ServiceType.Awareness.GenerateRequestNumber();

        await awarenessRepository.AddAsync(awareness);
        return awareness;
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateAwarenessCommand request,
        Awareness awareness,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var existing = await applicationRequestSharedService.IsExistingRequestAsync(
            request.Model.RequestNumber,
            cancellationToken
        );

        if (existing)
        {
            await applicationRequestSharedService.RemoveDraftIfExistsAsync(
                request.Model.RequestNumber,
                cancellationToken
            );

            if (!string.IsNullOrWhiteSpace(request.Model.RequestNumber))
            {
                awareness.RequestNumber = request.Model.RequestNumber!;
                awarenessRepository.Update(awareness);
            }

            return await UpdateExistingInboxAsync(request, awareness, cancellationToken);
        }

        return await CreateNewInboxAsync(request, awareness, linkedAccount, cancellationToken);
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateAwarenessCommand request,
        Awareness awareness,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationRequestSharedService.GetInboxByRequestNumberAsync(
            request.Model.RequestNumber!,
            cancellationToken
        );

        if (inbox is null)
            throw new InvalidOperationException(
                $"ApplicationInboxRequest not found for RequestNumber '{request.Model.RequestNumber}'"
            );

        inbox.ShortName = awareness.NameEn;
        inbox.FKStatusId = (int)ApplicationRequestStatus.UnderProcessing;
        inbox.ProcessId = (int)RequestProcessType.New;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateAwarenessCommand request,
        Awareness awareness,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var service = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.FKServiceId == request.Model.FKServiceId,
            cancellationToken
        );

        var city = await lookupRepository.FindByConditionAsync(
            x => x.Id == request.Model.AwarenessPlace.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.Model.AwarenessPlace.FKLocationId,
            cancellationToken
        );

        var inbox = new ApplicationInboxRequest
        {
            ServiceNameAr = service?.ServiceNameAr,
            ServiceNameEn = service?.ServiceNameEn,
            RequestNumber = awareness.RequestNumber,
            CityAr = city?.LookupAr,
            CityEn = city?.LookupEn,
            ShortName = request.Model.AwarenessMainData.NameEn,
            FKStatusId = (int)ApplicationRequestStatus.UnderProcessing,
            FKServiceId = request.Model.FKServiceId,
            IssueDateGregorian = request.Model.AwarenessDate.IssueDateGregorian,
            DueDateGregorian = request.Model.AwarenessDate.DueDateGregorian,
            HostPlaceAr = location?.NameAr ?? request.Model.AwarenessPlace.LocationDescription,
            HostPlaceEn = location?.NameEn ?? request.Model.AwarenessPlace.LocationDescription,
            FkCityId = request.Model.AwarenessPlace.FKCityId,
            FkLocationId = location?.Id,
            FkRegionId = request.Model.AwarenessPlace.FKRegionId,
            NameAr = request.Model.AwarenessMainData.NameAr,
            NameEn = request.Model.AwarenessMainData.NameEn,
            EntityAr = linkedAccount.EntityType.NameAr,
            EntityEn = linkedAccount.EntityType.Name,
            ProcessId = (int)RequestProcessType.New,
            TimeProcessing = 50,
            FkLinkedAccountId = userContext.LinkedAccountId.Value
        };

        await applicationInboxRequestRepository.AddAsync(inbox);
        return inbox;
    }
}
