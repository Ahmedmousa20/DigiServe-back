using AutoMapper;
using core.Extensions;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Queries.GetDraft;

internal sealed class GetWorkshopDraftHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IMapper mapper
) : IRequestHandler<GetWorkshopDraftQuery, CreateWorkshopModel>
{
    public async Task<CreateWorkshopModel> Handle(GetWorkshopDraftQuery request, CancellationToken cancellationToken)
    {
        var workshopDraft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var model = workshopDraft.JsonValue.Deserialize<CreateWorkshopModel>();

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
