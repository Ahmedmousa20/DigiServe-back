using AutoMapper;
using core.Entities.Services.Summit.Conferences.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Commands.UpdateInternal;

public class UpdateConferenceInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Conference> conferenceRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateConferenceInternalCommand>
{
    public async Task Handle(UpdateConferenceInternalCommand request, CancellationToken cancellationToken)
    {
        var conference = (
            await conferenceRepository.FindByConditionAsync(x => x.Id == request.Model.Id)
        ).FirstOrDefault();

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == conference.RequestNumber,
            cancellationToken
        );

        #region date Change
        conference.IssueDateGregorian = request.Model.IssueDateGregorian;
        conference.IssueDateHijri = request.Model.IssueDateHijri;
        conference.DueDateGregorian = request.Model.DueDateGregorian;
        conference.DueDateHijri = request.Model.DueDateHijri;
        conference.TimeFrom = request.Model.TimeFrom;
        conference.TimeTo = request.Model.TimeTo;

        inbox.IssueDateGregorian = request.Model.IssueDateGregorian;
        inbox.IssueDateHijri = request.Model.IssueDateHijri;
        inbox.DueDateGregorian = request.Model.DueDateGregorian;
        inbox.DueDateHijri = request.Model.DueDateHijri;
        inbox.IssueAppointment = request.Model.TimeFrom;
        inbox.DueAppointment = request.Model.TimeTo;
        #endregion

        #region name change
        conference.NameAr = request.Model.NameAr;
        conference.NameEn = request.Model.NameEn;
        conference.ShortName = request.Model.ShortName;

        inbox.NameAr = request.Model.NameAr;
        inbox.NameEn = request.Model.NameEn;
        inbox.ShortName = request.Model.ShortName;
        #endregion

        #region place change
        conference.FKRegionId = request.Model.FKRegionId;
        conference.FKCityId = request.Model.FKCityId;
        conference.WorkplanDocId = request.Model.WorkplanDocId;

        inbox.FkRegionId = request.Model.FKRegionId;
        inbox.FkCityId = request.Model.FKCityId;
        #endregion


        conferenceRepository.Update(conference);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
