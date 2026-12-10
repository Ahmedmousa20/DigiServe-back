using AutoMapper;
using core.Models.Services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Queries.GetToComplete;

internal sealed class GetWorkshopModificationToCompleteDataHandler(
    IMapper mapper,
    IWorkshopModificationRepository workshopModificationRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetWorkshopModificationToCompleteDataQuery, WorkshopModificationRequirementsCompletionModel>
{
    public async Task<WorkshopModificationRequirementsCompletionModel> Handle(
        GetWorkshopModificationToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var workshopModificaion = await workshopModificationRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        var model = mapper.Map<WorkshopModificationRequirementsCompletionModel>(workshopModificaion);
        model.MeetingRequestDetails.InternationalAttendeesNumber = workshopModificaion
            .Workshop
            .InternationalAttendeesNumber;
        model.MeetingRequestDetails.LocalAttendeesNumber = workshopModificaion.Workshop.LocalAttendeesNumber;
        model.MeetingRequestModificationPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                workshopModificaion.FKLocationId.HasValue
                    ? workshopModificaion.FKLocationId.Value
                    : workshopModificaion.Workshop.FKLocationId,
                cancellationToken
            );
        model.MeetingRequestDetails.FKServiceId = workshopModificaion.Workshop.FKServiceId;

        model.MeetingRequestModificationPlaceModel.HallIds = workshopModificaion
            .WorkshopModificationHalls.Select(x => new MeetingWriteHallModel { FkHallId = x.FKHallId })
            .ToList();

        return model;
    }
}
