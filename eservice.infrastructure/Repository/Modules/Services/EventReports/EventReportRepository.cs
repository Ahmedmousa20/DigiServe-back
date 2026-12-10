using core.Entities.services;
using core.Entities.Setting;
using core.Models.Services;
using core.Models.Services.EventsReports.ReadModels;
using infra.Repository.Modules.Services.Exhbition.Commercials.New;
using infra.Repository.Modules.Services.Exhbition.Consumptives.New;
using infra.Repository.Modules.Services.Exhbition.Informatives.New;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;
using infra.Repository.Modules.Services.Summits.Conferences.New;
using infra.Repository.Modules.Services.Summits.Forums.New;
using infra.Repository.Modules.Services.Summits.Seminars.New;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.EventReports;

public sealed class EventReportRepository : GenericRepository<EventReport>, IEventReportRepository
{
    private readonly IGatheringRepository _gatheringRepository;
    private readonly IInternshipRepository _internshipRepository;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly ILectureRepository _lectureRepository;
    private readonly IInformativeRepository _informativeRepository;
    private readonly ICommercialRepository _commercialRepository;
    private readonly IConsumptiveRepository _consumptiveRepository;
    private readonly IAccompanyingCommercialRepository _accompanyingCommercialRepository;
    private readonly IAccompanyingConsumptiveRepository _accompanyingConsumptiveRepository;
    private readonly ISeminarRepository _seminarRepository;
    private readonly IConferenceRepository _conferenceRepository;
    private readonly IForumRepository _forumRepository;
    private readonly IUserContext _userContext;

    public EventReportRepository(
        ApplicationDBContext context,
        IGatheringRepository gatheringRepository,
        IInternshipRepository internshipRepository,
        IWorkshopRepository workshopRepository,
        ILectureRepository lectureRepository,
        IInformativeRepository informativeRepository,
        ICommercialRepository commercialRepository,
        IConsumptiveRepository consumptiveRepository,
        IAccompanyingCommercialRepository accompanyingCommercialRepository,
        IAccompanyingConsumptiveRepository accompanyingConsumptiveRepository,
        ISeminarRepository seminarRepository,
        IConferenceRepository conferenceRepository,
        IForumRepository forumRepository,
        IUserContext userContext
    )
        : base(context)
    {
        _gatheringRepository = gatheringRepository;
        _internshipRepository = internshipRepository;
        _workshopRepository = workshopRepository;
        _lectureRepository = lectureRepository;
        _informativeRepository = informativeRepository;
        _commercialRepository = commercialRepository;
        _consumptiveRepository = consumptiveRepository;
        _accompanyingCommercialRepository = accompanyingCommercialRepository;
        _accompanyingConsumptiveRepository = accompanyingConsumptiveRepository;
        _seminarRepository = seminarRepository;
        _conferenceRepository = conferenceRepository;
        _forumRepository = forumRepository;
        _userContext = userContext;
    }

    public async Task<EventReport?> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<EventReport>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<bool> ExistsForUserAndRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<EventReport>()
            .AsNoTracking()
            .AnyAsync(x => x.RequestNumber == requestNumber, cancellationToken);
    }

    public async Task<RelatedRequestsModel> GetRequestReport(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .EventReport.AsNoTracking()
            .Where(x => x.RequestNumber == requestNumber)
            .Select(x => new RelatedRequestsModel
            {
                Id = x.Id,
                RequestNumber = x.RequestNumber,
                StatusNameAr = "تم التقديم بنجاح",
                StatusNameEn = "Successfully submitted",
                ProcessNameAr = "تقرير ما بعد الفعالية",
                ProcessNameEn = "Post-event report",
                CreationDate = x.CreationDate,
                FKStatusId = 0,
                ApplicationNumber = x.ApplicationNumber,
                FKServiceId = 500,
                ProcessId = 0,
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ReportBaseRequestReadModel?> GetReportHeaderDataByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var inbox = await context
            .Set<ApplicationInboxRequest>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber, cancellationToken);

        if (inbox is null)
            return null;

        var model = MapFromInbox(inbox);

        var serviceModel = await GetFromServiceTableAsync(inbox.FKServiceId, inbox.RequestNumber, cancellationToken);

        MergeMissing(serviceModel, model);

        return serviceModel;
    }

    private async Task<ReportBaseRequestReadModel?> GetFromServiceTableAsync(
        int serviceId,
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        return (ServiceType)serviceId switch
        {
            ServiceType.Gathering => await _gatheringRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Workshop => await _workshopRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Internship => await _internshipRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Lecture => await _lectureRepository.GetForReportRequestAsync(requestNumber, cancellationToken),

            ServiceType.Informative => await _informativeRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Commercial => await _commercialRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Consumptive => await _consumptiveRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Conference => await _conferenceRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.AccompanyingCommercial => await _accompanyingCommercialRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.AccompanyingConsumptive => await _accompanyingConsumptiveRepository.GetForReportRequestAsync(
                requestNumber,
                cancellationToken
            ),

            ServiceType.Forum => await _forumRepository.GetForReportRequestAsync(requestNumber, cancellationToken),

            ServiceType.Seminar => await _seminarRepository.GetForReportRequestAsync(requestNumber, cancellationToken),

            _ => null,
        };
    }

    private static ReportBaseRequestReadModel MapFromInbox(ApplicationInboxRequest inbox)
    {
        return new ReportBaseRequestReadModel
        {
            ApplicationNumber = inbox.ApplicationNumber,
            RequestNumber = inbox.RequestNumber,

            NameAr = inbox.NameAr,
            NameEn = inbox.NameEn,

            ManagerNameAr = inbox.EmployeeNameAr,
            ManagerNameEn = inbox.EmployeeNameEn,

            CityAr = inbox.CityAr,
            CityEn = inbox.CityEn,

            RegionAr = inbox.Region != null ? inbox.Region.LookupAr : null,
            RegionEn = inbox.Region != null ? inbox.Region.LookupEn : null,

            EventTypeNameAr = inbox.ServiceNameAr,
            EventTypeNameEn = inbox.ServiceNameEn,

            IssueDateGregorian = inbox.IssueDateGregorian,
            DueDateGregorian = inbox.DueDateGregorian,

            EventLocationAr = inbox.HostPlaceAr,
            EventLocationEn = inbox.HostPlaceEn,

            EventLocationAreaInSquareMeters = inbox.HostPlace != null ? inbox.HostPlace.TotalArea : null,
        };
    }

    private static void MergeMissing(ReportBaseRequestReadModel target, ReportBaseRequestReadModel? source)
    {
        if (source is null)
            return;

        target.ApplicationNumber ??= source.ApplicationNumber;
    }

    private static string? Prefer(string? current, string? fallback)
    {
        return string.IsNullOrWhiteSpace(current) ? fallback : current;
    }

    private static readonly int[] OptionalReportServiceIds =
    {
        (int)ServiceType.Gathering,
        (int)ServiceType.Workshop,
        (int)ServiceType.Internship,
        (int)ServiceType.Lecture,
        (int)ServiceType.Exhibition,
        (int)ServiceType.VisaAttestationRequest,
    };

    public async Task<RequiredEventReportCheckModel> CheckUserOverdueRequiredReportAsync(
        CancellationToken cancellationToken = default
    )
    {
        var blockingDate = DateTime.Today.AddDays(-14);

        var overdueRequest = await context
            .ApplicationInboxRequests.AsNoTracking()
            .Where(x =>
                x.CreationUserId == _userContext.ProfileId.Value
                && x.ProcessId == (int)ApplicationProcessType.New
                && x.FKStatusId == (int)ApplicationRequestStatus.LicenseIssued
                && !OptionalReportServiceIds.Contains(x.FKServiceId)
                && x.DueDateGregorian.HasValue
                && x.DueDateGregorian.Value.Date < blockingDate
                && !context.EventReport.Any(report => report.RequestNumber == x.RequestNumber)
            )
            .OrderBy(x => x.DueDateGregorian)
            .Select(x => new RequiredEventReportCheckModel
            {
                RequestNumber = x.RequestNumber,
                ApplicationNumber = x.ApplicationNumber,
                HasOverdueRequiredReport = true,
            })
            .FirstOrDefaultAsync(cancellationToken);

        return overdueRequest
            ?? new RequiredEventReportCheckModel
            {
                RequestNumber = null,
                ApplicationNumber = null,
                HasOverdueRequiredReport = false,
            };
    }
}
