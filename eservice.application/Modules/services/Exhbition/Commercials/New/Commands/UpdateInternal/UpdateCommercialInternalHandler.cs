using AutoMapper;
using core.Entities.Services.Exhibition.Commercials.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.UpdateInternal;

public class UpdateCommercialInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Commercial> commercialRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateCommercialInternalCommand>
{
    public async Task Handle(UpdateCommercialInternalCommand request, CancellationToken cancellationToken)
    {
        var commercial = (
            await commercialRepository.FindByConditionAsync(x => x.Id == request.Model.Id)
        ).FirstOrDefault();
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == commercial.RequestNumber,
            cancellationToken
        );

        commercial.NameAr = request.Model.NameAr;
        commercial.NameEn = request.Model.NameEn;
        commercial.ShortName = request.Model.ShortName;
        commercial.IssueDateGregorian = request.Model.IssueDateGregorian;
        commercial.IssueDateHijri = request.Model.IssueDateHijri;
        commercial.DueDateGregorian = request.Model.DueDateGregorian;
        commercial.DueDateHijri = request.Model.DueDateHijri;
        commercial.TimeFrom = request.Model.TimeFrom;
        commercial.TimeTo = request.Model.TimeTo;

        commercial.FKRegionId = request.Model.FKRegionId;
        commercial.FKCityId = request.Model.FKCityId;
        commercial.Neighborhood = request.Model.Neighborhood;
        commercial.Street = request.Model.Street;
        commercial.LocationLink = request.Model.LocationLink;
        commercial.LocationDescription = request.Model.LocationDescription;

        commercial.WorkplanDocId = request.Model.WorkplanDocId;
        commercial.MunicipalLicenseDocId = request.Model.MunicipalLicenseDocId;
        commercial.EventLayoutDocId = request.Model.EventLayoutDocId;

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

        commercialRepository.Update(commercial);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
