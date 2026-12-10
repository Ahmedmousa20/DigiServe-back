using AutoMapper;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Queries.GetToComplete;

internal sealed class GetInternshipModificationToCompleteDataHandler(
    IMapper mapper,
    IInternshipModificationRepository internshipModificationRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetInternshipModificationToCompleteDataQuery, InternshipModificationRequirementsCompletionModel>
{
    public async Task<InternshipModificationRequirementsCompletionModel> Handle(
        GetInternshipModificationToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var internshipModificaion = await internshipModificationRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<InternshipModificationRequirementsCompletionModel>(internshipModificaion);

        model.MeetingRequestDetails.InternationalAttendeesNumber = internshipModificaion
            .Internship
            .InternationalAttendeesNumber;
        model.MeetingRequestDetails.LocalAttendeesNumber = internshipModificaion.Internship.LocalAttendeesNumber;
        model.MeetingRequestModificationPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                internshipModificaion.FKLocationId.HasValue
                    ? internshipModificaion.FKLocationId.Value
                    : internshipModificaion.Internship.FKLocationId,
                cancellationToken
            );

        model.MeetingRequestModificationPlaceModel.HallIds = internshipModificaion
            .InternshipModificationHalls.Select(x => new MeetingWriteHallModel { FkHallId = x.FKHallId })
            .ToList();
        return model;
    }
}
