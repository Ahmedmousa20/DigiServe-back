using AutoMapper;
using core.Entities.Services.Exhibition.Informatives.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.UpdateInternal;

internal class UpdateInformativeInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Informative> informativeRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateInformativeInternalCommand>
{
    public async Task Handle(UpdateInformativeInternalCommand request, CancellationToken cancellationToken)
    {
        var informative = (
            await informativeRepository.FindByConditionAsync(x => x.Id == request.Model.Id)
        ).FirstOrDefault();
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == informative.RequestNumber,
            cancellationToken
        );

        informative.NameAr = request.Model.NameAr;
        informative.NameEn = request.Model.NameEn;
        informative.IssueDateGregorian = request.Model.IssueDateGregorian;
        informative.IssueDateHijri = request.Model.IssueDateHijri;
        informative.DueDateGregorian = request.Model.DueDateGregorian;
        informative.DueDateHijri = request.Model.DueDateHijri;
        informative.TimeFrom = request.Model.TimeFrom;
        informative.TimeTo = request.Model.TimeTo;

        informative.Region = request.Model.Region;
        informative.City = request.Model.City;
        informative.FKRegionId = request.Model.FKRegionId;
        informative.FKCityId = request.Model.FKCityId;
        informative.Neighborhood = request.Model.Neighborhood;
        informative.Street = request.Model.Street;
        informative.LocationLink = request.Model.LocationLink;
        informative.LocationDescription = request.Model.LocationDescription;

        informative.WorkplanDocId = request.Model.WorkplanDocId;
        informative.MunicipalLicenseDocId = request.Model.MunicipalLicenseDocId;
        informative.EventLayoutDocId = request.Model.EventLayoutDocId;
        informative.ProductOwnershipDocId = request.Model.ProductOwnershipDocId;

        inbox.NameAr = request.Model.NameAr;
        inbox.NameEn = request.Model.NameEn;
        inbox.IssueDateGregorian = request.Model.IssueDateGregorian;
        inbox.IssueDateHijri = request.Model.IssueDateHijri;
        inbox.DueDateGregorian = request.Model.DueDateGregorian;
        inbox.DueDateHijri = request.Model.DueDateHijri;
        inbox.FkRegionId = request.Model.FKRegionId;
        inbox.FkCityId = request.Model.FKCityId;
        inbox.IssueAppointment = request.Model.TimeFrom;
        inbox.DueAppointment = request.Model.TimeTo;

        informativeRepository.Update(informative);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
