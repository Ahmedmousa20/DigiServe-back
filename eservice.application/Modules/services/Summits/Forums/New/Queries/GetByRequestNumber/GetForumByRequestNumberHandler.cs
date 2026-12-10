using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Summit.Forum.New.Steps;
using core.Models.Services.Summit.Forums;
using core.Models.Services.Summit.Forums.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.Forums.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Forums.New.Queries.GetByRequestNumber;

public class GetForumByRequestNumberHandler(
    IUserContext userContext,
    IForumRepository forumRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetForumByRequestNumberQuery, CreateForumModel>
{
    public async Task<CreateForumModel> Handle(
        GetForumByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var forum = await forumRepository.getByRequestNumberWithIncludes(request.RequestNumber, cancellationToken);

        if (forum is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == forum.RequestNumber);

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CreateForumModel
        {
            SummitClassificationAndTitle = mapper.Map<ForumClassificationAndTitleModel>(forum),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(forum),
            SummitDate = mapper.Map<SummitDateModel>(forum),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(forum),
            SummitPlace = mapper.Map<SummitPlaceModel>(forum),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(forum),
            ForumParticipantsData = mapper.Map<ForumParticipantsDataModel>(forum),
            SummitDetails = mapper.Map<ForumDetailsModel>(forum),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(forum),
        };

        model.RequestNumber = forum.RequestNumber;
        model.Id = forum.Id;
        model.CreationDate = forum.CreationDate;
        model.CreationUserId = forum.CreationUserId;
        model.LastUpdateUserId = forum.LastUpdateUserId;
        model.LastUpdateDate = forum.LastUpdateDate;
        model.SummitDetails.CityNameAr = forum.CityObject.SubLookupAr;
        model.SummitDetails.CityNameEn = forum.CityObject.SubLookupEn;
        model.SummitDetails.LocationNameAr = forum.Location?.NameAr;
        model.SummitDetails.LocationNameEn = forum.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
