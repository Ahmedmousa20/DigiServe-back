using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;

public class AccompanyingConsumptiveRepository
    : GenericRepository<AccompanyingConsumptive>,
        IAccompanyingConsumptiveRepository
{
    public AccompanyingConsumptiveRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<AccompanyingConsumptive> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .AccompanyingConsumptive.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.AccompanyingConsumptiveTargetGroups)
            .Include(x => x.AccompanyingConsumptiveTargetEntities)
            .Include(x => x.AccompanyingConsumptiveLocalPreviousEventLocation)
            .Include(x => x.AccompanyingConsumptiveMediaCoverageLevels)
            .Include(x => x.AccompanyingConsumptiveSideEvent)
            .Include(x => x.AccompanyingConsumptiveSponsors)
            .Include(x => x.CityObject)
            .Include(x => x.Location)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.AccompanyingConsumptiveExternalSpeakers)
            .Include(x => x.AccompanyingConsumptiveParticipatingCountries)
            .Include(x => x.AccompanyingConsumptiveInternalSpeakers)
            .Include(x => x.AccompanyingConsumptiveProducts)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AccompanyingConsumptive> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .AccompanyingConsumptive.Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Category)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.EconomicSection)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.AccompanyingConsumptiveTargetGroups)
            .ThenInclude(u => u.TargetGroup)
            .Include(x => x.AccompanyingConsumptiveMediaCoverageLevels)
            .ThenInclude(u => u.MediaCoverageLevel)
            .Include(x => x.AccompanyingConsumptiveLocalPreviousEventLocation)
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
            .Include(x => x.AccompanyingConsumptiveTargetEntities)
            .ThenInclude(u => u.TargetEntity)
            .Include(x => x.AccompanyingConsumptiveSponsors)
            .Include(x => x.AccompanyingConsumptiveSideEvent)
            .Include(x => x.AccompanyingConsumptiveExternalSpeakers)
            .Include(x => x.AccompanyingConsumptiveParticipatingCountries)
            .ThenInclude(x => x.Country)
            .Include(x => x.AccompanyingConsumptiveInternalSpeakers)
            .ThenInclude(x => x.Speaker)
            .Include(x => x.AccompanyingConsumptiveProducts)
            .ThenInclude(x => x.ProductType)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .AccompanyingConsumptive.AsNoTracking()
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
                RentedAreaInSquareMeters = EF.Property<decimal?>(x, "AmountOfRentedSpace"),
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
