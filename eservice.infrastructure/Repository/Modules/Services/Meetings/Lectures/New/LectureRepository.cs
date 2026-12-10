using core.Entities.Services.Meetings.Lecture.New;
using core.Models.Services.EventsReports.ReadModels;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Meetings.Lectures.New;

public sealed class LectureRepository : GenericRepository<Lecture>, ILectureRepository
{
    public LectureRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<Lecture> GetByIdForReviewByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context
            .Set<Lecture>()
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

    public Task<Lecture> GetByIdForReviewByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Set<Lecture>()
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
            .Include(x => x.LectureMediaCoverageLevels)
            .ThenInclude(x => x.MediaCoverageLevel)
            .FirstAsync(cancellationToken);
    }

    public async Task<Lecture> GetByIdForSaveDraftAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Lectures.Include(x => x.Service).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Lecture> GetByIdForCompleteByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Lectures.AsNoTracking()
            .Include(x => x.Halls)
            .Include(x => x.LectureMediaCoverageLevels)
            .Include(x => x.City)
            .Include(x => x.Location)
            .FirstAsync(x => x.RequestNumber == requestNumber);
    }

    public Task<Lecture> GetByRequestNumberForUpdateAsync(string requestNumber, CancellationToken cancellationToken) =>
        context
            .Set<Lecture>()
            .Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Halls)
            .Include(x => x.LectureMediaCoverageLevels)
            .FirstAsync(cancellationToken);

    public async Task<string> GetRequestNumberByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Lectures.Where(x => x.Id == id).Select(x => x.RequestNumber).FirstAsync(cancellationToken);

    public async Task<ReportBaseRequestReadModel?> GetForReportRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return await context
            .Lectures.AsNoTracking()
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
                DueDateGregorian = x.IssueDateGregorian,

                EventLocationAr = x.Location.NameAr,
                EventLocationEn = x.Location.NameEn,

                EventLocationAreaInSquareMeters = x.Location.TotalArea,
                RentedAreaInSquareMeters = (decimal?)x.AmountOfRentedArea,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
