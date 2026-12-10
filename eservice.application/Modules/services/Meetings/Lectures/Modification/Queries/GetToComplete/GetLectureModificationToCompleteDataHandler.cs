using AutoMapper;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Queries.GetToComplete;

internal sealed class GetLectureModificationToCompleteDataHandler(
    IMapper mapper,
    ILectureModificationRepository lectureModificationRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository
) : IRequestHandler<GetLectureModificationToCompleteDataQuery, LectureModificationRequirementsCompletionModel>
{
    public async Task<LectureModificationRequirementsCompletionModel> Handle(
        GetLectureModificationToCompleteDataQuery request,
        CancellationToken cancellationToken
    )
    {
        var lectureModificaion = await lectureModificationRepository.GetByIdForCompleteByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );
        var model = mapper.Map<LectureModificationRequirementsCompletionModel>(lectureModificaion);
        model.MeetingRequestDetails.InternationalAttendeesNumber = lectureModificaion
            .Lecture
            .InternationalAttendeesNumber;
        model.MeetingRequestDetails.LocalAttendeesNumber = lectureModificaion.Lecture.LocalAttendeesNumber;
        model.MeetingRequestModificationPlaceModel.EventVenueSpace =
            await capabilitiesHeadquarterRepository.GetLocationTotalAreaByIdAsync(
                lectureModificaion.FKLocationId.HasValue
                    ? lectureModificaion.FKLocationId.Value
                    : lectureModificaion.Lecture.FKLocationId,
                cancellationToken
            );
        model.MeetingRequestModificationPlaceModel.HallIds = lectureModificaion
            .LectureModificationHalls.Select(x => new MeetingWriteHallModel { FkHallId = x.FKHallId })
            .ToList();

        return model;
    }
}
