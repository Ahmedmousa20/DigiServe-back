using AutoMapper;
using core.Entities.Services.Exhibition.Consumptives.New;
using infra.Repository.Modules.Services.ApplicationRequests;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.UpdateInternal;

public class UpdateConsumptiveInternalHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Consumptive> ConsumptiveRepository,
    IGenericRepository<ConsumptiveDates> ConsumptiveDatesRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateConsumptiveInternalCommand>
{
    public async Task Handle(UpdateConsumptiveInternalCommand request, CancellationToken cancellationToken)
    {
        var Consumptive = (
            await ConsumptiveRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.ConsumptiveDates
            )
        ).FirstOrDefault();
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == Consumptive.RequestNumber,
            cancellationToken
        );

        Consumptive.NameAr = request.Model.NameAr;
        Consumptive.NameEn = request.Model.NameEn;
        Consumptive.ShortName = request.Model.ShortName;
        Consumptive.IssueDateGregorian = request.Model.IssueDateGregorian;
        Consumptive.IssueDateHijri = request.Model.IssueDateHijri;
        Consumptive.DueDateGregorian = request.Model.DueDateGregorian;
        Consumptive.DueDateHijri = request.Model.DueDateHijri;
        Consumptive.TimeFrom = request.Model.TimeFrom;
        Consumptive.TimeTo = request.Model.TimeTo;

        Consumptive.FKRegionId = request.Model.FKRegionId;
        Consumptive.FKCityId = request.Model.FKCityId;
        Consumptive.Neighborhood = request.Model.Neighborhood;
        Consumptive.Street = request.Model.Street;
        Consumptive.LocationLink = request.Model.LocationLink;
        Consumptive.LocationDescription = request.Model.LocationDescription;

        Consumptive.WorkplanDocId = request.Model.WorkplanDocId;
        Consumptive.MunicipalLicenseDocId = request.Model.MunicipalLicenseDocId;
        Consumptive.EventLayoutDocId = request.Model.EventLayoutDocId;
        Consumptive.IsEventHeldOnSeparateDays = request.Model.IsEventHeldOnSeparateDays;
        Consumptive.TotalDays = request.Model.TotalDays;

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

        var isSeparateDays = request.Model.IsEventHeldOnSeparateDays == true;
        if (isSeparateDays)
        {
            // Switching to separate days: the continuous period no longer applies.
            Consumptive.IssueDateGregorian = null;
            Consumptive.IssueDateHijri = null;
            Consumptive.DueDateGregorian = null;
            Consumptive.DueDateHijri = null;
            inbox.IssueDateGregorian = null;
            inbox.IssueDateHijri = null;
            inbox.DueDateGregorian = null;
            inbox.DueDateHijri = null;
        }

        // Separate-day periods are always replaced; switching to continuous days leaves none.
        ConsumptiveDatesRepository.RemoveRange(Consumptive.ConsumptiveDates);
        Consumptive.ConsumptiveDates = new List<ConsumptiveDates>();
        if (isSeparateDays && request.Model.ConsumptiveDates is not null && request.Model.ConsumptiveDates.Count() > 0)
        {
            Consumptive.ConsumptiveDates = mapper.Map<IList<ConsumptiveDates>>(request.Model.ConsumptiveDates);
            Consumptive.ConsumptiveDates.ToList().ForEach(h => h.Id = 0);
        }

        ConsumptiveRepository.Update(Consumptive);
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
