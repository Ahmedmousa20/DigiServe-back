using core.Entities.Services.Meetings.Workshops;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Meetings.Workshops.New;

public sealed class WorkshopRepository : GenericRepository<Workshop>, IWorkshopRepository
{
    public WorkshopRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<Workshop> GetByIdForReviewByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context
            .Set<Workshop>()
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
            .Include(x => x.CreationUser)
            .FirstAsync(cancellationToken);
    }

    public Task<Workshop> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Set<Workshop>()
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
            .Include(x => x.ActiveParticipant)
            .Include(x => x.EventManager)
            .ThenInclude(u => u.DocumentType)
            .Include(x => x.EventManager)
            .ThenInclude(u => u.EducationLevel)
            .Include(x => x.EventManager)
            .ThenInclude(u => u.Gander)
            .Include(x => x.LocationCategory)
            .Include(x => x.Region)
            .Include(x => x.Service)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.CreationUser)
            .Include(x => x.ParticipantType)
            .Include(x => x.WorkshopMediaCoverageLevels)
            .ThenInclude(x => x.MediaCoverageLevel)
            .FirstAsync(cancellationToken);
    }

    public async Task<Workshop> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Workshops.Include(x => x.Service).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Workshop> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Workshops.AsNoTracking()
            .Include(x => x.City)
            .Include(x => x.Location)
            .Include(x => x.Halls)
            .Include(x => x.WorkshopMediaCoverageLevels)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public Task<Workshop> GetByRequestNumberForUpdateAsync(string requestNumber, CancellationToken cancellationToken) =>
        context
            .Set<Workshop>()
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Halls)
            .Include(x => x.WorkshopMediaCoverageLevels)
            .FirstAsync(cancellationToken);

    public async Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Workshops.Where(x => x.Id == id).Select(x => x.RequestNumber).FirstAsync(cancellationToken);

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Workshops.AsNoTracking()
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
