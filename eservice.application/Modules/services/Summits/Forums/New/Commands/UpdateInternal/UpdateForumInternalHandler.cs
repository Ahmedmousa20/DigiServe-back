using AutoMapper;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using forumModel = core.Entities.Services.Summit.Forums.New.Forum;

namespace services.Modules.services.Summits.Forums.New.Commands.UpdateInternal;

public class UpdateForumsInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<forumModel> forumRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateForumInternalCommand>
{
    public async Task Handle(UpdateForumInternalCommand request, CancellationToken cancellationToken)
    {
        var forum = (await forumRepository.FindByConditionAsync(x => x.Id == request.Model.Id)).FirstOrDefault();
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == forum.RequestNumber,
            cancellationToken
        );

        forum.NameAr = request.Model.NameAr;
        forum.NameEn = request.Model.NameEn;
        forum.ShortName = request.Model.ShortName;
        forum.IssueDateGregorian = request.Model.IssueDateGregorian;
        forum.IssueDateHijri = request.Model.IssueDateHijri;
        forum.DueDateGregorian = request.Model.DueDateGregorian;
        forum.DueDateHijri = request.Model.DueDateHijri;
        forum.TimeFrom = request.Model.TimeFrom;
        forum.TimeTo = request.Model.TimeTo;

        forum.FKRegionId = request.Model.FKRegionId;
        forum.FKCityId = request.Model.FKCityId;
        //forum.Neighborhood = request.Model.Neighborhood;
        //forum.Street = request.Model.Street;
        //forum.LocationLink = request.Model.LocationLink;
        //forum.LocationDescription = request.Model.LocationDescription;

        forum.WorkplanDocId = request.Model.WorkplanDocId;
        //forum.MunicipalLicenseDocId = request.Model.MunicipalLicenseDocId;
        //forum.EventLayoutDocId = request.Model.EventLayoutDocId;

        inbox.NameAr = request.Model.NameAr;
        inbox.NameEn = request.Model.NameEn;
        inbox.ShortName = request.Model.ShortName;
        inbox.IssueDateGregorian = request.Model.IssueDateGregorian;
        inbox.IssueDateHijri = request.Model.IssueDateHijri;
        inbox.DueDateGregorian = request.Model.DueDateGregorian;
        inbox.DueDateHijri = request.Model.DueDateHijri;
        inbox.IssueAppointment = request.Model.TimeFrom;
        inbox.DueAppointment = request.Model.TimeTo;
        inbox.FkRegionId = request.Model.FKRegionId;
        inbox.FkCityId = request.Model.FKCityId;

        forumRepository.Update(forum);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
