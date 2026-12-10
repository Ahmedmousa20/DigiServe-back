using core.Entities.Accounts;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Entities.Services.Meetings;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Entities.Services.Meetings.Internships.New;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Summit;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Entities.Services.Summit.Conferences.New;
using core.Entities.Services.Summit.Forums.New;
using core.Entities.Services.Summit.Seminars.New;
using System.Linq.Expressions;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static core.Enum.Enum;
using LectureRequest = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace services.CronJobs.EmaraReport;

public sealed class EmaraReportDataProvider(IServiceProvider serviceProvider) : IEmaraReportDataProvider
{
    /// <summary>
    /// The columns that live on the service request itself rather than on the inbox row.
    /// </summary>
    private sealed record ServiceDetails(
        string RequestNumber,
        int LinkedAccountId,
        string? AccountPhone,
        string? RequestPhone,
        int? LocalParticipants,
        string? StartDateHijri,
        string? EndDateHijri,
        TimeOnly? TimeFrom,
        TimeOnly? TimeTo
    );

    public async Task<IReadOnlyList<EmaraReportRow>> GetNewEventsLicensedAsync(
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default
    )
    {
        // ApplicationInboxRequest.LicenseIssueDate holds the Saudi date only, so it cannot place an issue before or
        // after the cut-off time. The approval log is written at the moment the request reaches LicenseIssued and
        // carries a UTC timestamp. Modification approvals log the modification's process, so New keeps them out;
        // taking each request's first approval keeps a repeated callback from reporting the same event twice.
        var licensedRequestNumbers = await Query<RequestActionLog>()
            .Where(x =>
                x.FkActionTypeId == (int)ApplicationInboxActionType.RequestApproved
                && x.FkProcessId == (int)ApplicationProcessType.New
                && x.CreationDate < toUtc
            )
            .GroupBy(x => x.RequestNumber)
            .Where(g => g.Min(x => x.CreationDate) >= fromUtc)
            .Select(g => g.Key)
            .ToListAsync(cancellationToken);

        if (licensedRequestNumbers.Count == 0)
            return [];

        var inboxes = await Query<ApplicationInboxRequest>()
            .Where(x =>
                licensedRequestNumbers.Contains(x.RequestNumber)
                && x.ProcessId == (int)ApplicationProcessType.New
                && x.FKServiceId != (int)ServiceType.VisaAttestationRequest
            )
            .Select(x => new
            {
                x.RequestNumber,
                x.FkLinkedAccountId,
                x.ApplicationNumber,
                x.FKServiceId,
                x.NameAr,
                x.EntityAr,
                x.HostPlaceAr,
                Region = x.Region != null ? x.Region.LookupAr : null,
                City = x.City != null ? x.City.SubLookupAr : x.CityAr,
                x.IssueAppointment,
                x.DueAppointment,
            })
            .ToListAsync(cancellationToken);

        var details = new Dictionary<string, ServiceDetails>();

        foreach (var serviceGroup in inboxes.GroupBy(x => (ServiceType)x.FKServiceId))
        {
            var requestNumbers = serviceGroup.Select(x => x.RequestNumber).ToList();

            foreach (var detail in await GetServiceDetailsAsync(serviceGroup.Key, requestNumbers, cancellationToken))
                details.TryAdd(detail.RequestNumber, detail);
        }

        var organizerNames = await GetOrganizerNamesAsync(
            inboxes
                .Select(x => details.TryGetValue(x.RequestNumber, out var d) ? d.LinkedAccountId : x.FkLinkedAccountId)
                .OfType<int>()
                .Distinct()
                .ToList(),
            cancellationToken
        );

        return inboxes
            .Select(inbox =>
            {
                details.TryGetValue(inbox.RequestNumber, out var detail);

                return new EmaraReportRow(
                    // The number the applicant and the ministry see, e.g. "CFS2026-70381".
                    ApplicationNumber: FirstNonEmpty(inbox.ApplicationNumber),
                    EventName: inbox.NameAr,
                    // The name of the account the request was filed under, from that account type's own table; the
                    // inbox entity name is the fallback.
                    OrganizerName: FirstNonEmpty(
                        organizerNames.GetValueOrDefault(detail?.LinkedAccountId ?? inbox.FkLinkedAccountId ?? 0),
                        inbox.EntityAr
                    ),
                    VenueName: inbox.HostPlaceAr,
                    Region: inbox.Region,
                    City: inbox.City,
                    // The organizer's account manager phone is verified and the same on every request of that
                    // organizer; the phone typed on the request is the fallback.
                    OrganizerMobile: FirstNonEmpty(detail?.AccountPhone, detail?.RequestPhone),
                    // From the service request itself, not the inbox row.
                    StartDateHijri: DateOnlyPart(detail?.StartDateHijri),
                    EndDateHijri: DateOnlyPart(detail?.EndDateHijri),
                    LocalParticipants: detail?.LocalParticipants,
                    // Same precedence as the portal event: the inbox row carries the time only when an employee
                    // edited the dates internally, so the service request is the primary source.
                    StartTime: detail?.TimeFrom ?? inbox.IssueAppointment,
                    EndTime: detail?.TimeTo ?? inbox.DueAppointment
                );
            })
            .OrderBy(x => x.ApplicationNumber, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// The Arabic name of each linked account. An account has exactly one type, and each type keeps its name on its own
    /// table (company, governmental body, hosting venue, speaker, association, charity, training centre), so whichever
    /// one exists is taken. Same order as <c>LinkedAccountRepository</c> uses for <c>CompanyNameAr</c>.
    /// </summary>
    private async Task<Dictionary<int, string?>> GetOrganizerNamesAsync(
        List<int> linkedAccountIds,
        CancellationToken cancellationToken
    ) =>
        linkedAccountIds.Count == 0
            ? []
            : await Query<LinkedAccount>()
                .Where(x => linkedAccountIds.Contains(x.Id))
                // EF translates these navigations to LEFT JOINs, so a missing account type yields null, not an exception.
                .Select(x => new
                {
                    x.Id,
                    Name = (string?)x.Company!.NameAr
                        ?? x.Governmental!.Name
                        ?? x.CapabilitiesHeadquarter!.NameAr
                        ?? x.Speaker!.FullNameAr
                        ?? x.ProfessionalScientificHealthAssociation.AssociationName
                        ?? x.CharitableOrganization.AssociationName
                        ?? x.TrainingCenter.AssociationName,
                })
                .ToDictionaryAsync(x => x.Id, x => (string?)x.Name, cancellationToken);

    private Task<List<ServiceDetails>> GetServiceDetailsAsync(
        ServiceType serviceType,
        List<string> requestNumbers,
        CancellationToken cancellationToken
    ) =>
        serviceType switch
        {
            ServiceType.Workshop => FromMeetingAsync<Workshop>(
                requestNumbers,
                x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.PhoneNumber,
                    x.LocalAttendeesNumber,
                    x.IssueDateHijri,
                    x.DueDateHijri,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            // A lecture is a single-day event with no end date, so its start date is also its end date.
            ServiceType.Lecture => FromMeetingAsync<LectureRequest>(
                requestNumbers,
                x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.PhoneNumber,
                    x.LocalAttendeesNumber,
                    x.IssueDateHijri,
                    x.IssueDateHijri,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            ServiceType.Internship => FromMeetingAsync<Internship>(
                requestNumbers,
                x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.PhoneNumber,
                    x.LocalAttendeesNumber,
                    x.IssueDateHijri,
                    x.DueDateHijri,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),
            ServiceType.Gathering => FromMeetingAsync<Gathering>(
                requestNumbers,
                x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.PhoneNumber,
                    x.LocalAttendeesNumber,
                    x.IssueDateHijri,
                    x.DueDateHijri,
                    x.IssueAppointment,
                    x.DueAppointment
                ),
                cancellationToken
            ),

            ServiceType.Conference => FromSummitAsync<Conference>(requestNumbers, cancellationToken),
            ServiceType.Forum => FromSummitAsync<Forum>(requestNumbers, cancellationToken),
            ServiceType.Seminar => FromSummitAsync<Seminar>(requestNumbers, cancellationToken),
            ServiceType.AccompanyingCommercial => FromSummitAsync<AccompanyingCommercial>(
                requestNumbers,
                cancellationToken
            ),
            ServiceType.AccompanyingConsumptive => FromSummitAsync<AccompanyingConsumptive>(
                requestNumbers,
                cancellationToken
            ),

            // Exhibition requests keep their times on the concrete entity, so each one is projected on its own.
            ServiceType.Commercial => Query<Commercial>()
                .Where(x => requestNumbers.Contains(x.RequestNumber))
                .Select(x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.MobileNumber,
                    x.LocalAttendeesNumber,
                    x.IssueDateHijri,
                    x.DueDateHijri,
                    x.TimeFrom,
                    x.TimeTo
                ))
                .ToListAsync(cancellationToken),
            ServiceType.Informative => Query<Informative>()
                .Where(x => requestNumbers.Contains(x.RequestNumber))
                .Select(x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.MobileNumber,
                    x.LocalAttendeesNumber,
                    x.IssueDateHijri,
                    x.DueDateHijri,
                    x.TimeFrom,
                    x.TimeTo
                ))
                .ToListAsync(cancellationToken),
            // A consumptive exhibition records one attendee total with no local / international split.
            ServiceType.Consumptive => Query<Consumptive>()
                .Where(x => requestNumbers.Contains(x.RequestNumber))
                .Select(x => new ServiceDetails(
                    x.RequestNumber,
                    x.FKLinkedAccountId,
                    x.LinkedAccount.PhoneNumber,
                    x.MobileNumber,
                    x.AttendeesNumber,
                    x.IssueDateHijri,
                    x.DueDateHijri,
                    x.TimeFrom,
                    x.TimeTo
                ))
                .ToListAsync(cancellationToken),

            // Any other service still gets its row from the inbox data alone.
            _ => Task.FromResult(new List<ServiceDetails>()),
        };

    // Each meeting type passes its own projection: the end date lives on the concrete entity (and a lecture has none).
    private Task<List<ServiceDetails>> FromMeetingAsync<TEntity>(
        List<string> requestNumbers,
        Expression<Func<TEntity, ServiceDetails>> projection,
        CancellationToken cancellationToken
    )
        where TEntity : MeetingRequest =>
        Query<TEntity>()
            .Where(x => requestNumbers.Contains(x.RequestNumber))
            .Select(projection)
            .ToListAsync(cancellationToken);

    private Task<List<ServiceDetails>> FromSummitAsync<TEntity>(
        List<string> requestNumbers,
        CancellationToken cancellationToken
    )
        where TEntity : SummitRequest =>
        Query<TEntity>()
            .Where(x => requestNumbers.Contains(x.RequestNumber))
            .Select(x => new ServiceDetails(
                x.RequestNumber,
                x.FKLinkedAccountId,
                x.LinkedAccount.PhoneNumber,
                // the contact mobile first, then the event owner's
                x.PhoneNumber ?? x.MobileNumber,
                x.LocalAttendeesNumber,
                x.IssueDateHijri,
                x.DueDateHijri,
                x.TimeFrom,
                x.TimeTo
            ))
            .ToListAsync(cancellationToken);

    private IQueryable<TEntity> Query<TEntity>()
        where TEntity : class =>
        serviceProvider.GetRequiredService<IGenericRepository<TEntity>>().Query().AsNoTracking();

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();

    /// <summary>
    /// Some Hijri dates were saved with a time part ("1448-05-25T00:00:00.000Z"); the report shows the date only.
    /// </summary>
    private static string? DateOnlyPart(string? hijriDate) =>
        string.IsNullOrWhiteSpace(hijriDate) ? hijriDate : hijriDate.Trim().Split('T', ' ')[0];
}
