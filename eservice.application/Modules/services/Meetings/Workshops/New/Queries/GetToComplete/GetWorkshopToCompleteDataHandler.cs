using AutoMapper;
using core.Entities.Services;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using core.Models.Services.Meetings.Workshops.New.ReadModels;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetToComplete;

internal sealed class GetWorkshopToCompleteDataHandler(
    IWorkshopRepository workshopRepository,
    IMapper mapper,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetWorkshopToCompleteDataQuery, WorkshopRequirementsCompletionModel>
{
    public async Task<WorkshopRequirementsCompletionModel> Handle(
        GetWorkshopToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var workshop = await workshopRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<WorkshopRequirementsCompletionModel>(workshop);
        model.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataModel>(workshop);
        model.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressModel>(workshop);
        model.MeetingRequestCategoryAndAddressModel.MeetingMediaCoverageLevels = workshop
            .WorkshopMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
            {
                FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
            })
            .ToList();
        model.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceModel>(workshop);
        model.MeetingHostPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                workshop.FKLocationId,
                cancellationToken
            );
        model.MeetingHostPlaceModel.HallIds = workshop
            .Halls.Select(hall => new MeetingWriteHallModel() { FkHallId = hall.FKHallId })
            .ToList();
        model.MeetingRequestDataModel = mapper.Map<MeetingRequestDataModel>(workshop);
        model.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalModel>(workshop);
        model.ServiceAttachmentModel.Urls = (
            await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == request.RequestNumber)
        )
            .Select(x => x.AttachmentUrl)
            .ToList();

        model.MeetingRequestDetails = mapper.Map<WorkshopDetailsReadModel>(workshop);
        model.MeetingDate = mapper.Map<WorkshopRequestModificationDateModel>(workshop);
        return model;
    }
}
