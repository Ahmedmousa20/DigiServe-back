using AutoMapper;
using core.Extensions;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Queries.GetDraft;

internal sealed class GetGatheringDraftHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IMapper mapper
) : IRequestHandler<GetGatheringDraftQuery, CreateGatheringModel>
{
    public async Task<CreateGatheringModel> Handle(GetGatheringDraftQuery request, CancellationToken cancellationToken)
    {
        var workshopDraft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var model = workshopDraft.JsonValue.Deserialize<CreateGatheringModel>();
        model.RequestNumber = request.RequestNumber;
        if (model.MeetingHostPlaceModel.HasValue() && model.MeetingHostPlaceModel.FKLocationId.HasValue)
        {
            model.MeetingHostPlaceModel.EventVenueSpace =
                await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                    model.MeetingHostPlaceModel.FKLocationId.Value,
                    cancellationToken
                );
        }
        return model;
    }
}
