using core.Entities.Services.Exhibition.Commercials.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Exhbition.Commercials.New;

public class CommercialRepository : GenericRepository<Commercial>, ICommercialRepository
{
    public CommercialRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<Commercial> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Commercial.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.CommercialTargetGroups)
            .Include(x => x.CommercialTargetEntities)
            .Include(x => x.CommercialLocalPreviousEventLocation)
            .Include(x => x.CommercialInternationalPreviousEventLocation)
            .Include(x => x.CommercialMediaCoverageLevels)
            .Include(x => x.CommercialProduct)
            .Include(x => x.CommercialSideEvent)
            .Include(x => x.CommercialSponsors)
            .Include(x => x.CityObject)
            .Include(x => x.Location)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Commercial> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Commercial.Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Category)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.EconomicSection)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.CommercialTargetGroups)
            .ThenInclude(u => u.TargetGroup)
            .Include(x => x.CommercialMediaCoverageLevels)
            .ThenInclude(u => u.MediaCoverageLevel)
            .Include(x => x.CommercialInternationalPreviousEventLocation)
            .ThenInclude(u => u.Country)
            .Include(x => x.CommercialLocalPreviousEventLocation)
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
            .Include(x => x.CommercialProduct)
            .Include(x => x.CommercialTargetEntities)
            .ThenInclude(u => u.TargetEntity)
            .Include(x => x.CommercialProduct)
            .Include(x => x.CommercialSponsors)
            .Include(x => x.CommercialSideEvent)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Commercial.AsNoTracking()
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
