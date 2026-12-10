using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Exhbition.Consumptives.New;

public class ConsumptiveRepository : GenericRepository<Consumptive>, IConsumptiveRepository
{
    public ConsumptiveRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<Consumptive> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Consumptive.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.ConsumptiveTargetGroups)
            .Include(x => x.ConsumptiveTargetEntities)
            .Include(x => x.ConsumptiveLocalPreviousEventLocation)
            .Include(x => x.ConsumptiveDates)
            .Include(x => x.ConsumptiveMediaCoverageLevels)
            .Include(x => x.ConsumptiveProduct)
            .Include(x => x.ConsumptiveSideEvent)
            .Include(x => x.ConsumptiveSponsors)
            .Include(x => x.ConsumptivePaymentMethods)
            .Include(x => x.ConsumptiveAttendanceType)
            .Include(x => x.ConsumptiveSponsors)
            .Include(x => x.CityObject)
            .Include(x => x.Location)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Consumptive> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Consumptive.Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Category)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.EconomicSection)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.ConsumptiveTargetGroups)
            .ThenInclude(u => u.TargetGroup)
            .Include(x => x.ConsumptiveMediaCoverageLevels)
            .ThenInclude(u => u.MediaCoverageLevel)
            .Include(x => x.ConsumptiveDates)
            .Include(x => x.ConsumptiveLocalPreviousEventLocation)
            .ThenInclude(u => u.City)
            .Include(x => x.Halls)
            .ThenInclude(u => u.Hall)
            // EventManager -> DocumentType
            .Include(x => x.EventManager)
            .ThenInclude(em => em.DocumentType)
            // EventManager -> Nationality
            .Include(x => x.EventManager)
            .ThenInclude(em => em.Nationality)
            // EventManager -> Gender
            .Include(x => x.EventManager)
            .ThenInclude(em => em.Gander)
            // EventManager -> EducationLevel
            .Include(x => x.EventManager)
            .ThenInclude(em => em.EducationLevel)
            .Include(x => x.EventManager)
            .ThenInclude(em => em.Gander)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Nationality)
            .Include(x => x.ConsumptiveProduct)
            .ThenInclude(x => x.ProductType)
            .Include(x => x.ConsumptiveTargetEntities)
            .ThenInclude(u => u.TargetEntity)
            .Include(x => x.ConsumptiveSponsors)
            .Include(x => x.ConsumptiveSideEvent)
            .Include(x => x.ConsumptivePaymentMethods)
            .ThenInclude(u => u.PaymentMethod)
            .Include(x => x.ConsumptiveAttendanceType)
            .ThenInclude(u => u.AttendanceType)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<Consumptive> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.Consumptive.Include(x => x.ConsumptiveDates).FirstAsync(x => x.RequestNumber == requestNumber);

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Consumptive.AsNoTracking()
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.Location)
            .Include(x => x.EconomicSection)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.Category)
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

                CityAr = x.CityObject.SubLookupAr,
                CityEn = x.CityObject.SubLookupEn,

                RegionAr = x.RegionObject.LookupAr,
                RegionEn = x.RegionObject.LookupEn,

                EventTypeNameAr = x.Service.NameAr,
                EventTypeNameEn = x.Service.Name,

                SectionAr = x.EconomicSection.NameAr,
                SectionEn = x.EconomicSection.NameEn,

                GroupAr = x.ClassificationGroup.NameAr,
                GroupEn = x.ClassificationGroup.Name,

                CategoryAr = x.Category.NameAr,
                CategoryEn = x.Category.NameEn,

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
