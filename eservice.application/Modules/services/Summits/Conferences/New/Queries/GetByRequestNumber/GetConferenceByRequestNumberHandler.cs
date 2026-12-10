using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Summit.Conference.New.Steps;
using core.Models.Services.Summit.Conferences;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.Conferences.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Conferences.New.Queries.GetByRequestNumber;

public class GetConferenceByRequestNumberHandler(
    IUserContext userContext,
    IConferenceRepository conferenceRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetConferenceByRequestNumberQuery, CreateConferenceModel>
{
    public async Task<CreateConferenceModel> Handle(
        GetConferenceByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var conference = await conferenceRepository.getByRequestNumberWithIncludes(
            request.RequestNumber,
            cancellationToken
        );

        if (conference is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == conference.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CreateConferenceModel
        {
            SummitClassificationAndTitle = mapper.Map<ConferenceClassificationAndTitleModel>(conference),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(conference),
            SummitDate = mapper.Map<SummitDateModel>(conference),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(conference),
            SummitPlace = mapper.Map<SummitPlaceModel>(conference),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(conference),
            ConferenceParticipantsData = mapper.Map<ConferenceParticipantsDataModel>(conference),
            SummitDetails = mapper.Map<SummitDetailsModel>(conference),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(conference),
        };

        model.RequestNumber = conference.RequestNumber;
        model.Id = conference.Id;
        model.CreationDate = conference.CreationDate;
        model.CreationUserId = conference.CreationUserId;
        model.LastUpdateUserId = conference.LastUpdateUserId;
        model.LastUpdateDate = conference.LastUpdateDate;
        model.SummitDetails.CityNameAr = conference.CityObject.SubLookupAr;
        model.SummitDetails.CityNameEn = conference.CityObject.SubLookupEn;
        model.SummitDetails.LocationNameAr = conference.Location?.NameAr;
        model.SummitDetails.LocationNameEn = conference.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
