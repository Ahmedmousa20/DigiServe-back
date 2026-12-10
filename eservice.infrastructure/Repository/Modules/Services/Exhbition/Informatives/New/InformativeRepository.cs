using core.Entities.Services.Exhibition.Informatives.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Exhbition.Informatives.New;

public class InformativeRepository : GenericRepository<Informative>, IInformativeRepository
{
    public InformativeRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<Informative> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Informative.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.CityObject)
            .Include(x => x.LocationCategory)
            .Include(x => x.ProductServiceType)
            .Include(x => x.InformativeTargetGroups)
            .Include(x => x.InformativePaymentMethods)
            .Include(x => x.InformativeMediaCoverageLevels)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Informative.AsNoTracking()
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Where(x => x.RequestNumber == requestNumber)
            .Select(x => new ReportBaseRequestReadModel
            {
                RequestNumber = x.RequestNumber,

                NameAr = x.NameAr,
                NameEn = x.NameEn,

                ManagerNameAr = x.EventManager.FullNameAr,
                ManagerNameEn = x.EventManager.FullNameEn,
                MobileNumber = x.EventManager.PhoneNumber,

                CityAr = x.CityObject.SubLookupAr ?? x.City,
                CityEn = x.CityObject.SubLookupEn ?? x.City,

                RegionAr = x.RegionObject.LookupAr ?? x.Region,
                RegionEn = x.RegionObject.LookupEn ?? x.Region,

                EventTypeNameAr = x.Service.NameAr,
                EventTypeNameEn = x.Service.Name,

                IssueDateGregorian = x.IssueDateGregorian,
                DueDateGregorian = x.DueDateGregorian,

                EventLocationAr = x.Location.NameAr,
                EventLocationEn = x.Location.NameEn,

                EventLocationAreaInSquareMeters = (double)x.EventVenueSpace,
                RentedAreaInSquareMeters = x.AmountOfRentedSpace,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
