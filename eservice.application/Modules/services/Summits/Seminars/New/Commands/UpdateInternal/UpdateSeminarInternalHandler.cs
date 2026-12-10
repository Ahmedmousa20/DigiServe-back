using AutoMapper;
using core.Entities.Services.Summit.Seminars.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Summits.Seminars.New.Commands.UpdateInternal;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.UpdateInternal;

public class UpdateSeminarInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Seminar> SeminarRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateSeminarInternalCommand>
{
    public async Task Handle(UpdateSeminarInternalCommand request, CancellationToken cancellationToken)
    {
        var Seminar = (await SeminarRepository.FindByConditionAsync(x => x.Id == request.Model.Id)).FirstOrDefault();

        if (Seminar != null)
        {
            var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == Seminar.RequestNumber,
                cancellationToken
            );

            Seminar.NameAr = request.Model.NameAr;
            Seminar.NameEn = request.Model.NameEn;
            Seminar.ShortName = request.Model.ShortName;
            Seminar.IssueDateGregorian = request.Model.IssueDateGregorian;
            Seminar.IssueDateHijri = request.Model.IssueDateHijri;
            Seminar.DueDateGregorian = request.Model.DueDateGregorian;
            Seminar.DueDateHijri = request.Model.DueDateHijri;
            Seminar.TimeFrom = request.Model.TimeFrom;
            Seminar.TimeTo = request.Model.TimeTo;

            Seminar.FKRegionId = request.Model.FKRegionId;
            Seminar.FKCityId = request.Model.FKCityId;

            Seminar.WorkplanDocId = request.Model.WorkplanDocId;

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

            SeminarRepository.Update(Seminar);
            applicationInboxRequestRepository.Update(inbox);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
