using AutoMapper;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.UpdateInternal;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.UpdateInternal;

public class UpdateAccompanyingConsumptiveInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateAccompanyingConsumptiveInternalCommand>
{
    public async Task Handle(UpdateAccompanyingConsumptiveInternalCommand request, CancellationToken cancellationToken)
    {
        var accompanyingConsumptive = (
            await AccompanyingConsumptiveRepository.FindByConditionAsync(x => x.Id == request.Model.Id)
        ).FirstOrDefault();

        if (accompanyingConsumptive != null)
        {
            var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == accompanyingConsumptive.RequestNumber,
                cancellationToken
            );

            accompanyingConsumptive.NameAr = request.Model.NameAr;
            accompanyingConsumptive.NameEn = request.Model.NameEn;
            accompanyingConsumptive.ShortName = request.Model.ShortName;
            accompanyingConsumptive.IssueDateGregorian = request.Model.IssueDateGregorian;
            accompanyingConsumptive.IssueDateHijri = request.Model.IssueDateHijri;
            accompanyingConsumptive.DueDateGregorian = request.Model.DueDateGregorian;
            accompanyingConsumptive.DueDateHijri = request.Model.DueDateHijri;
            accompanyingConsumptive.TimeFrom = request.Model.TimeFrom;
            accompanyingConsumptive.TimeTo = request.Model.TimeTo;

            accompanyingConsumptive.FKRegionId = request.Model.FKRegionId;
            accompanyingConsumptive.FKCityId = request.Model.FKCityId;

            accompanyingConsumptive.WorkplanDocId = request.Model.WorkplanDocId;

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

            AccompanyingConsumptiveRepository.Update(accompanyingConsumptive);
            applicationInboxRequestRepository.Update(inbox);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
