using AutoMapper;
using core.Entities.Services;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetToComplete;

internal sealed class GetGatheringToCompleteDataHandler(
    IGatheringRepository gatheringRepository,
    IMapper mapper,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetGatheringToCompleteDataQuery, GatheringRequirementsCompletionModel>
{
    public async Task<GatheringRequirementsCompletionModel> Handle(
        GetGatheringToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var gathering = await gatheringRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<GatheringRequirementsCompletionModel>(gathering);
        model.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataModel>(gathering);
        model.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressModel>(gathering);
        model.MeetingRequestCategoryAndAddressModel.MeetingMediaCoverageLevels = gathering
            .GatheringMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
            {
                FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
            })
            .ToList();
        model.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceModel>(gathering);
        model.MeetingHostPlaceModel.HallIds = gathering
            .Halls.Select(x => new MeetingWriteHallModel() { FkHallId = x.FKHallId })
            .ToList();
        model.MeetingHostPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                gathering.FKLocationId,
                cancellationToken
            );
        model.MeetingRequestDataModel = mapper.Map<MeetingRequestDataModel>(gathering);
        model.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalModel>(gathering);
        model.ServiceAttachmentModel.Urls = (
            await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == request.RequestNumber)
        )
            .Select(x => x.AttachmentUrl)
            .ToList();

        model.MeetingRequestDetails = mapper.Map<GatheringDetailsReadModel>(gathering);
        model.MeetingDate = mapper.Map<GatheringRequestModificationDateModel>(gathering);

        return model;
    }
}
