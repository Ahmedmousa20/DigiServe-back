using core.Entities.Services.Meetings.Gatherings.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using ServiceEntity = core.Entities.Master.Service;

namespace infra.Repository.Modules.Services.Meetings.Gatherings.New;

public sealed class GatheringRepository : GenericRepository<Gathering>, IGatheringRepository
{
    public GatheringRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<Gathering> GetByIdForReviewAsync(int id, CancellationToken cancellationToken = default)
    {
        return context
            .Set<Gathering>()
            .Where(x => x.Id == id)
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Group)
            .Include(x => x.LinkedAccount)
            .Include(x => x.ParticipantType)
            .Include(x => x.EconomicSection)
            .Include(x => x.Category)
            .Include(x => x.EventManager)
            .Include(x => x.LocationCategory)
            .Include(x => x.Region)
            .Include(x => x.Service)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .FirstAsync(cancellationToken);
    }

    public Task<Gathering> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Set<Gathering>()
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.CreationUser)
            .ThenInclude(x => x.Nationality)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Gender)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.City)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.EducationLevel)
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Group)
            .Include(x => x.LinkedAccount)
            .ThenInclude(l => l.Company)
            .Include(x => x.ParticipantType)
            .Include(x => x.EconomicSection)
            .Include(x => x.Category)
            .Include(x => x.EventManager)
            .ThenInclude(x => x.DocumentType)
            .Include(x => x.EventManager)
            .ThenInclude(x => x.Nationality)
            .Include(x => x.EventManager)
            .ThenInclude(x => x.Gander)
            .Include(x => x.LocationCategory)
            .Include(x => x.Region)
            .Include(x => x.Service)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.CreationUser)
            .Include(x => x.ParticipantType)
            .Include(x => x.GatheringMediaCoverageLevels)
            .ThenInclude(x => x.MediaCoverageLevel)
            .Include(x => x.ActiveParticipant)
            .FirstAsync(cancellationToken);
    }

    public async Task<ServiceEntity> GetServiceByGatheringIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context
            .Set<Gathering>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Include(x => x.Service)
            .Select(x => x.Service)
            .FirstAsync(cancellationToken);
    }

    public async Task<Gathering> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Set<Gathering>().Include(x => x.Service).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Gathering> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<Gathering>()
            .AsNoTracking()
            .Include(x => x.Halls)
            .Include(x => x.GatheringMediaCoverageLevels)
            .Include(x => x.Location)
            .Include(x => x.City)
            .FirstAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public Task<Gathering> GetByRequestNumberForUpdateAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) =>
        context
            .Set<Gathering>()
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Halls)
            .Include(x => x.GatheringMediaCoverageLevels)
            .FirstAsync(cancellationToken);

    public async Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Gatherings.Where(x => x.Id == id).Select(x => x.RequestNumber).FirstAsync(cancellationToken);

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Gatherings.AsNoTracking()
            .Include(x => x.Service)
            .Include(x => x.City)
            .Include(x => x.Region)
            .Include(x => x.Location)
            .Include(x => x.EconomicSection)
            .Include(x => x.Group)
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

                CityAr = x.City.SubLookupAr,
                CityEn = x.City.SubLookupEn,

                RegionAr = x.Region.LookupAr,
                RegionEn = x.Region.LookupEn,

                EventTypeNameAr = x.Service.NameAr,
                EventTypeNameEn = x.Service.Name,

                SectionAr = x.EconomicSection.NameAr,
                SectionEn = x.EconomicSection.NameEn,

                GroupAr = x.Group.NameAr,
                GroupEn = x.Group.Name,

                CategoryAr = x.Category.NameAr,
                CategoryEn = x.Category.NameEn,

                IssueDateGregorian = x.IssueDateGregorian,

                // DueDateGregorian exists in most Meeting children, not base
                DueDateGregorian = EF.Property<DateTime?>(x, "DueDateGregorian"),

                EventLocationAr = x.Location.NameAr,
                EventLocationEn = x.Location.NameEn,

                EventLocationAreaInSquareMeters = x.Location.TotalArea,
                RentedAreaInSquareMeters = (decimal?)x.AmountOfRentedArea,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
