using core.Entities.Services.Meetings.Internships.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Meetings.Internships.New;

public sealed class InternshipRepository : GenericRepository<Internship>, New.IInternshipRepository
{
    public InternshipRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<Internship> GetByIdForReviewByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context
            .Set<Internship>()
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

    public Task<Internship> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Set<Internship>()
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
            .ThenInclude(x => x.Gander)
            .Include(x => x.EventManager)
            .ThenInclude(x => x.Nationality)
            .Include(x => x.EventManager)
            .ThenInclude(x => x.DocumentType)
            .Include(x => x.LocationCategory)
            .Include(x => x.Region)
            .Include(x => x.Service)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.CreationUser)
            .Include(x => x.ParticipantType)
            .Include(x => x.InternshipMediaCoverageLevels)
            .ThenInclude(x => x.MediaCoverageLevel)
            .Include(x => x.InternshipType)
            .Include(x => x.ActiveParticipant)
            .FirstAsync(cancellationToken);
    }

    public async Task<Internship> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Internships.Include(x => x.Service).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Internship> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Internships.AsNoTracking()
            .Include(x => x.Location)
            .Include(x => x.City)
            .Include(x => x.Halls)
            .Include(x => x.InternshipMediaCoverageLevels)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public Task<Internship> GetByRequestNumberForUpdateAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) =>
        context
            .Set<Internship>()
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Halls)
            .Include(x => x.InternshipMediaCoverageLevels)
            .FirstAsync(cancellationToken);

    public async Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Internships.Where(x => x.Id == id).Select(x => x.RequestNumber).FirstAsync(cancellationToken);

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Internships.AsNoTracking()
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
