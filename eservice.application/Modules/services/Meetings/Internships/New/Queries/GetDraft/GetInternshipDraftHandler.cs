using AutoMapper;
using core.Extensions;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Queries.GetDraft;

internal sealed class GetInternshipDraftHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IApplicantDraftRepository applicantDraftRepository,
    IMapper mapper
) : IRequestHandler<GetInternshipDraftQuery, CreateInternshipModel>
{
    public async Task<CreateInternshipModel> Handle(
        GetInternshipDraftQuery request,
        CancellationToken cancellationToken
    )
    {
        var workshopDraft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var model = workshopDraft.JsonValue.Deserialize<CreateInternshipModel>();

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
