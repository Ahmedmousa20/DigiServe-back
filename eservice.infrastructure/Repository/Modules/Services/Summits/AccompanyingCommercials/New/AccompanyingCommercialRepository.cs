using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;

public class AccompanyingCommercialRepository
    : GenericRepository<AccompanyingCommercial>,
        IAccompanyingCommercialRepository
{
    public AccompanyingCommercialRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<AccompanyingCommercial> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .AccompanyingCommercial.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.AccompanyingCommercialTargetGroups)
            .Include(x => x.AccompanyingCommercialTargetEntities)
            .Include(x => x.AccompanyingCommercialLocalPreviousEventLocation)
            .Include(x => x.AccompanyingCommercialInternationalPreviousEventLocation)
            .Include(x => x.AccompanyingCommercialMediaCoverageLevels)
            .Include(x => x.AccompanyingCommercialSideEvent)
            .Include(x => x.AccompanyingCommercialSponsors)
            .Include(x => x.CityObject)
            .Include(x => x.Location)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.AccompanyingCommercialExternalSpeakers)
            .Include(x => x.AccompanyingCommercialParticipatingCountries)
            .Include(x => x.AccompanyingCommercialInternalSpeakers)
            .Include(x => x.AccompanyingCommercialProducts)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AccompanyingCommercial> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .AccompanyingCommercial.Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Category)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.EconomicSection)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.AccompanyingCommercialTargetGroups)
            .ThenInclude(u => u.TargetGroup)
            .Include(x => x.AccompanyingCommercialMediaCoverageLevels)
            .ThenInclude(u => u.MediaCoverageLevel)
            .Include(x => x.AccompanyingCommercialInternationalPreviousEventLocation)
            .ThenInclude(u => u.Country)
            .Include(x => x.AccompanyingCommercialLocalPreviousEventLocation)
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
            .Include(x => x.AccompanyingCommercialTargetEntities)
            .ThenInclude(u => u.TargetEntity)
            .Include(x => x.AccompanyingCommercialSponsors)
            .Include(x => x.AccompanyingCommercialSideEvent)
            .Include(x => x.AccompanyingCommercialExternalSpeakers)
            .Include(x => x.AccompanyingCommercialParticipatingCountries)
            .ThenInclude(x => x.Country)
            .Include(x => x.AccompanyingCommercialInternalSpeakers)
            .ThenInclude(x => x.Speaker)
            .Include(x => x.AccompanyingCommercialProducts)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .AccompanyingCommercial.AsNoTracking()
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
