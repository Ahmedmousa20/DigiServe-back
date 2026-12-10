using AutoMapper;
using core.Extensions;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetDraft;

internal sealed class GetLectureDraftHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IMapper mapper
) : IRequestHandler<GetLectureDraftQuery, CreateLectureModel>
{
    public async Task<CreateLectureModel> Handle(GetLectureDraftQuery request, CancellationToken cancellationToken)
    {
        var workshopDraft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var model = workshopDraft.JsonValue.Deserialize<CreateLectureModel>();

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
