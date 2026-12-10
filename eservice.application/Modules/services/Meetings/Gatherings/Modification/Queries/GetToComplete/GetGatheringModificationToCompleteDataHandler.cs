using AutoMapper;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Queries.GetToComplete;

internal sealed class GetGatheringModificationToCompleteDataHandler(
    IMapper mapper,
    IGatheringModificationRepository gatheringModificationRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetGatheringModificationToCompleteDataQuery, GatheringModificationRequirementsCompletionModel>
{
    public async Task<GatheringModificationRequirementsCompletionModel> Handle(
        GetGatheringModificationToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var gatheringModificaion = await gatheringModificationRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<GatheringModificationRequirementsCompletionModel>(gatheringModificaion);
        model.MeetingRequestDetails.InternationalAttendeesNumber = gatheringModificaion
            .Gathering
            .InternationalAttendeesNumber;
        model.MeetingRequestDetails.LocalAttendeesNumber = gatheringModificaion.Gathering.LocalAttendeesNumber;

        model.MeetingRequestModificationPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                gatheringModificaion.FKLocationId.HasValue
                    ? gatheringModificaion.FKLocationId.Value
                    : gatheringModificaion.Gathering.FKLocationId,
                cancellationToken
            );

        model.MeetingRequestModificationPlaceModel.HallIds = gatheringModificaion
            .GatheringModificationHalls.Select(x => new MeetingWriteHallModel { FkHallId = x.FKHallId })
            .ToList();
        return model;
    }
}
