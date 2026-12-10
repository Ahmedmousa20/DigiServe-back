using core.Entities.Services.Summit.Conferences.New;
using core.Models.Services.EventsReports.ReadModels;
using infra.Repository.Modules.Services.Summits.Conferences.New;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Exhbition.Conferences.New;

public class ConferenceRepository : GenericRepository<Conference>, IConferenceRepository
{
    public ConferenceRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<Conference> getByRequestNumberWithIncludes(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Conference.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.ConferenceTargetGroups)
            .Include(x => x.ConferenceTargetEntities)
            .Include(x => x.ConferenceLocalPreviousEventLocation)
            .Include(x => x.ConferenceInternationalPreviousEventLocation)
            .Include(x => x.ConferenceMediaCoverageLevels)
            .Include(x => x.ConferenceSideEvent)
            .Include(x => x.ConferenceSponsors)
            .Include(x => x.CityObject)
            .Include(x => x.Location)
            .Include(x => x.ConferenceInternalSpeakers)
            .Include(x => x.ConferenceExternalSpeaker)
            .Include(x => x.ConferenceParticipatingCountries)
                .ThenInclude(x => x.Country)
            .Include(x => x.Halls)
                .ThenInclude(x => x.Hall)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Conference> getDetailsByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Conference.Include(x => x.Location)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Category)
            .Include(x => x.ClassificationGroup)
            .Include(x => x.EconomicSection)
            .Include(x => x.Service)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.ConferenceInternalSpeakers)
                .ThenInclude(x => x.Speaker)
            .Include(x => x.ConferenceExternalSpeaker)
            .Include(x => x.ConferenceParticipatingCountries)
                .ThenInclude(x => x.Country)
            .Include(x => x.ConferenceTargetGroups)
                .ThenInclude(u => u.TargetGroup)
            .Include(x => x.ConferenceMediaCoverageLevels)
                .ThenInclude(u => u.MediaCoverageLevel)
            .Include(x => x.ConferenceInternationalPreviousEventLocation)
                .ThenInclude(u => u.Country)
            .Include(x => x.ConferenceLocalPreviousEventLocation)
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
            .Include(x => x.ConferenceTargetEntities)
                .ThenInclude(u => u.TargetEntity)
            .Include(x => x.ConferenceSponsors)
            .Include(x => x.ConferenceSideEvent)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Conference.AsNoTracking()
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
