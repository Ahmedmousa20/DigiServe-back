using AutoMapper;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.UpdateInternal;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.UpdateInternal;

public class UpdateAccompanyingCommercialInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<AccompanyingCommercial> accompanyingCommercialRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateAccompanyingCommercialInternalCommand>
{
    public async Task Handle(UpdateAccompanyingCommercialInternalCommand request, CancellationToken cancellationToken)
    {
        var accompanyingCommercial = (
            await accompanyingCommercialRepository.FindByConditionAsync(x => x.Id == request.Model.Id)
        ).FirstOrDefault();

        if (accompanyingCommercial != null)
        {
            var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == accompanyingCommercial.RequestNumber,
                cancellationToken
            );

            accompanyingCommercial.NameAr = request.Model.NameAr;
            accompanyingCommercial.NameEn = request.Model.NameEn;
            accompanyingCommercial.ShortName = request.Model.ShortName;
            accompanyingCommercial.IssueDateGregorian = request.Model.IssueDateGregorian;
            accompanyingCommercial.IssueDateHijri = request.Model.IssueDateHijri;
            accompanyingCommercial.DueDateGregorian = request.Model.DueDateGregorian;
            accompanyingCommercial.DueDateHijri = request.Model.DueDateHijri;
            accompanyingCommercial.TimeFrom = request.Model.TimeFrom;
            accompanyingCommercial.TimeTo = request.Model.TimeTo;

            accompanyingCommercial.FKRegionId = request.Model.FKRegionId;
            accompanyingCommercial.FKCityId = request.Model.FKCityId;

            accompanyingCommercial.WorkplanDocId = request.Model.WorkplanDocId;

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

            accompanyingCommercialRepository.Update(accompanyingCommercial);
            applicationInboxRequestRepository.Update(inbox);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
