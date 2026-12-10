using core.Entities.Services.Summit.Seminars.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.Seminars.New;

public class SeminarRepository : GenericRepository<Seminar>, ISeminarRepository
{
    public SeminarRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<Seminar> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Seminar.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.SeminarTargetGroups)
            .Include(x => x.SeminarTargetEntities)
            .Include(x => x.SeminarLocalPreviousEventLocation)
            .Include(x => x.SeminarInternationalPreviousEventLocation)
            .Include(x => x.SeminarMediaCoverageLevels)
            .Include(x => x.SeminarSideEvent)
            .Include(x => x.SeminarSponsors)
            .Include(x => x.CityObject)
            .Include(x => x.Location)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.SeminarExternalSpeakers)
            .Include(x => x.SeminarParticipatingCountries)
            .Include(x => x.SeminarInternalSpeakers)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Seminar> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Seminar.Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Category)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.EconomicSection)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.SeminarTargetGroups)
            .ThenInclude(u => u.TargetGroup)
            .Include(x => x.SeminarMediaCoverageLevels)
            .ThenInclude(u => u.MediaCoverageLevel)
            .Include(x => x.SeminarInternationalPreviousEventLocation)
            .ThenInclude(u => u.Country)
            .Include(x => x.SeminarLocalPreviousEventLocation)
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
            .Include(x => x.SeminarTargetEntities)
            .ThenInclude(u => u.TargetEntity)
            .Include(x => x.SeminarSponsors)
            .Include(x => x.SeminarSideEvent)
            .Include(x => x.SeminarExternalSpeakers)
            .Include(x => x.SeminarParticipatingCountries)
            .ThenInclude(x => x.Country)
            .Include(x => x.SeminarInternalSpeakers)
            .ThenInclude(x => x.Speaker)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Seminar.AsNoTracking()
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
                MobileNumber = x.EventManager.PhoneNumber ?? x.MobileNumber,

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
