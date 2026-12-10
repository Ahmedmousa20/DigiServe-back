using System.Globalization;
using System.Linq.Expressions;
using System.Text;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Exhibition;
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
using core.Models.Portal;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Services.FileUpload;
using static core.Enum.Enum;
using LectureRequest = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace services.Modules.Portal.Events;

public sealed class PortalEventService(
    IGenericRepository<ServicesCalender> servicesCalenderRepository,
    IGenericRepository<ApplicationInboxRequest> applicationInboxRequestRepository,
    IFileUploadService fileUploadService,
    IConfiguration configuration,
    IHttpClientFactory httpClientFactory,
    IServiceProvider serviceProvider
) : IPortalEventService
{
    private const string ApiKeyHeaderName = "X-Api-Key";
    /// <summary>
    /// The portal keeps one location text per event, and the city and region below are sent in Arabic,
    /// so the country is sent in Arabic too.
    /// </summary>
    private const string DefaultCountry = "المملكة العربية السعودية";
    private const string ExcludedDateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Appended to the configured endpoint to reach <c>POST api/event/eservice/remove</c>.
    /// </summary>
    private const string RemovePathSegment = "remove";

    /// <summary>
    /// The parts of the portal payload that live on the service request itself rather than on the inbox row.
    /// </summary>
    private sealed record PortalEventDetails(
        string? DescriptionEn,
        string? DescriptionAr,
        TimeOnly? TimeFrom,
        TimeOnly? TimeTo,
        DateTime? DateFrom = null,
        DateTime? DateTo = null,
        string? Neighborhood = null,
        string? ExcludedDates = null
    )
    {
        public static PortalEventDetails Empty { get; } = new(null, null, null, null);
    }

    public Task PublishNewApprovedRequestAsync(
        ApplicationInboxRequest request,
        CancellationToken cancellationToken = default
    ) => PublishAsync(request, ApplicationProcessType.New, cancellationToken);

    public Task PublishModificationApprovedRequestAsync(
        ApplicationInboxRequest request,
        CancellationToken cancellationToken = default
    ) => PublishAsync(request, ApplicationProcessType.Modification, cancellationToken);

    /// <summary>
    /// Shared push pipeline; <paramref name="requestType"/> tells the portal whether this is a new event or an
    /// update to one it already knows (e.g. <see cref="ApplicationProcessType.Modification"/>).
    /// </summary>
    private async Task PublishAsync(
        ApplicationInboxRequest request,
        ApplicationProcessType requestType,
        CancellationToken cancellationToken
    )
    {
        if (request is null)
        {
            return;
        }

        var calenderDocs = (
            await servicesCalenderRepository.FindByConditionAsync(x => x.RequestNumber == request.RequestNumber)
        )
            .Where(x => !string.IsNullOrWhiteSpace(x.DocId))
            .ToList();

        if (calenderDocs.Count == 0)
        {
            return;
        }

        await PortalEventLog.WriteAsync(
            "PORTAL EVENT PUSH STARTED - SERVICES CALENDER DATA FOUND",
            request.RequestNumber,
            $"""
            REQUEST TYPE: {requestType}
            APPLICATION NUMBER: {request.ApplicationNumber}
            CALENDER DOCS: {calenderDocs.Count}
            """
        );

        var (endpoint, apiKey) = ReadPortalConfiguration();

        var requestWithRelations =
            await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.Id == request.Id,
                // City is loaded here rather than relied on being tracked already: the license-issued flow
                // happens to load it while generating the license, but pushing from the request preview's
                // calendar tab does not.
                query => query.Include(x => x.Region).Include(x => x.City).Include(x => x.LocationCategory),
                cancellationToken
            ) ?? request;

        var details = await GetServiceDetailsAsync(requestWithRelations, cancellationToken);
        var model = BuildModel(requestWithRelations, details, requestType);

        model.Poster = (await TransferManyAsync(calenderDocs, CalenderDocType.Poster)).FirstOrDefault();
        model.EventVideo = (await TransferManyAsync(calenderDocs, CalenderDocType.Video)).FirstOrDefault();
        model.EventImages = await TransferManyAsync(calenderDocs, CalenderDocType.Images);

        await PostAsync(endpoint, apiKey, model, $"Portal event push failed for '{model.Name}'", cancellationToken);

        await PortalEventLog.WriteAsync(
            "PORTAL EVENT PUSH FINISHED SUCCESSFULLY WITHOUT ANY ERROR OR EXCEPTION",
            request.RequestNumber,
            $"""
            REQUEST TYPE: {requestType}
            APPLICATION NUMBER: {model.RequestNumber}
            ENDPOINT: {endpoint}
            """
        );
    }

    public async Task RemoveRequestAsync(string requestNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            return;

        var request = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        // The portal knows the event by the application number, not by our internal request number.
        var applicationNumber = request?.ApplicationNumber;

        if (string.IsNullOrWhiteSpace(applicationNumber))
            return;

        var (endpoint, apiKey) = ReadPortalConfiguration();

        await PostAsync(
            $"{endpoint}/{RemovePathSegment}",
            apiKey,
            new RemovePortalEventModel { RequestNumber = applicationNumber },
            $"Portal event removal failed for '{applicationNumber}'",
            cancellationToken
        );
    }

    private static AddPortalEventModel BuildModel(
        ApplicationInboxRequest request,
        PortalEventDetails details,
        ApplicationProcessType requestType
    )
    {
        var isPermanentLocation = IsPermanentLocation(request.LocationCategory);

        return new()
        {
            Name = request.NameEn,
            NameAr = request.NameAr,
            Description = details.DescriptionEn,
            DescriptionAr = details.DescriptionAr,
            // Events held on separate days span from the earliest to the latest of their date ranges.
            EventDateFrom = details.DateFrom ?? request.IssueDateGregorian,
            EventDateTo = details.DateTo ?? request.DueDateGregorian,
            ExcludedDates = details.ExcludedDates,
            // The inbox row only carries the appointment when an employee edited the dates internally, so the
            // service request itself is the primary source; the portal accepts null when neither knows the time.
            EventStartTime = (details.TimeFrom ?? request.IssueAppointment)?.ToTimeSpan(),
            EventEndTime = (details.TimeTo ?? request.DueAppointment)?.ToTimeSpan(),
            // Permanent site: the venue name (اسم المقر). Temporary site: the category (خيمة / مكان مفتوح ...),
            // because the inbox row there holds the applicant's free-text description instead of a venue.
            EventLocation = isPermanentLocation == false ? request.LocationCategory!.Name : request.HostPlaceEn,
            EventLocationAr = isPermanentLocation == false ? request.LocationCategory!.NameAr : request.HostPlaceAr,
            IsPermanentLocation = isPermanentLocation,
            Longitude = null,
            Latitude = null,
            Country = DefaultCountry,
            City = request.City?.SubLookupAr ?? request.CityAr,
            Region = request.Region?.LookupAr,
            // Only exhibitions and summits held in a temporary location carry a district; it stays null everywhere else.
            Neighborhood = details.Neighborhood,
            FkEventTypeId = null,
            FkSubServiceId = null,
            FkStatusId = null,
            EventStatusDate = request.LicenseIssueDate ?? DateTime.Now,
            RequestNumber = request.ApplicationNumber,
            RequestType = requestType,
            ServiceNameAr = request.ServiceNameAr,
            ServiceNameEn = request.ServiceNameEn,
        };
    }

    /// <summary>
    /// A location category belongs to a temporary site when its parent enum is a temporary location type -
    /// the same rule as <c>ApplicationRequestSharedService.IsLocationCategoryTemporarySiteAsync</c>.
    /// Null when the request carries no category.
    /// </summary>
    private static bool? IsPermanentLocation(EnumValue? locationCategory) =>
        locationCategory is null
            ? null
            : locationCategory.FkEnumMainId
                is not ((int)LocationType.TemporarySite or (int)LocationType.CommercialTemporarySite);

    private async Task<PortalEventDetails> GetServiceDetailsAsync(
        ApplicationInboxRequest request,
        CancellationToken cancellationToken
    ) =>
        (ServiceType)request.FKServiceId switch
        {
            ServiceType.Workshop => await FromMeetingAsync<Workshop>(request.RequestNumber, cancellationToken),
            ServiceType.Lecture => await FromMeetingAsync<LectureRequest>(request.RequestNumber, cancellationToken),
            ServiceType.Internship => await FromMeetingAsync<Internship>(request.RequestNumber, cancellationToken),
            ServiceType.Gathering => await FromMeetingAsync<Gathering>(request.RequestNumber, cancellationToken),

            ServiceType.Conference => await FromSummitAsync<Conference>(request.RequestNumber, cancellationToken),
            ServiceType.Forum => await FromSummitAsync<Forum>(request.RequestNumber, cancellationToken),
            ServiceType.Seminar => await FromSummitAsync<Seminar>(request.RequestNumber, cancellationToken),
            ServiceType.AccompanyingCommercial => await FromSummitAsync<AccompanyingCommercial>(
                request.RequestNumber,
                cancellationToken
            ),
            ServiceType.AccompanyingConsumptive => await FromSummitAsync<AccompanyingConsumptive>(
                request.RequestNumber,
                cancellationToken
            ),

            ServiceType.Commercial => await FromExhibitionAsync<Commercial>(
                request.RequestNumber,
                x => x.Description,
                x => x.DescriptionAr,
                x => x.TimeFrom,
                x => x.TimeTo,
                x => x.Neighborhood,
                cancellationToken
            ),
            ServiceType.Consumptive => await FromConsumptiveAsync(request.RequestNumber, cancellationToken),
            ServiceType.Informative => await FromExhibitionAsync<Informative>(
                request.RequestNumber,
                x => x.Description,
                x => x.DescriptionAr,
                x => x.TimeFrom,
                x => x.TimeTo,
                x => x.Neighborhood,
                cancellationToken
            ),

            _ => PortalEventDetails.Empty,
        };

    private async Task<PortalEventDetails> FromMeetingAsync<TEntity>(
        string requestNumber,
        CancellationToken cancellationToken
    )
        where TEntity : MeetingRequest =>
        Describe(
            await FindByConditionAsync<TEntity>(x => x.RequestNumber == requestNumber, cancellationToken),
            x => x.Description,
            x => x.Description,
            x => x.IssueAppointment,
            x => x.DueAppointment
        );

    private async Task<PortalEventDetails> FromSummitAsync<TEntity>(
        string requestNumber,
        CancellationToken cancellationToken
    )
        where TEntity : SummitRequest =>
        Describe(
            await FindByConditionAsync<TEntity>(x => x.RequestNumber == requestNumber, cancellationToken),
            x => x.Description,
            x => x.DescriptionAr,
            x => x.TimeFrom,
            x => x.TimeTo,
            x => x.Neighborhood
        );

    /// <summary>
    /// Exhibition requests keep their times and district on the concrete entity rather than on
    /// <see cref="ExhibitionRequest"/>, so the selectors are supplied by the caller.
    /// </summary>
    private async Task<PortalEventDetails> FromExhibitionAsync<TEntity>(
        string requestNumber,
        Func<TEntity, string?> description,
        Func<TEntity, string?> descriptionAr,
        Func<TEntity, TimeOnly?> timeFrom,
        Func<TEntity, TimeOnly?> timeTo,
        Func<TEntity, string?> neighborhood,
        CancellationToken cancellationToken
    )
        where TEntity : ExhibitionRequest =>
        Describe(
            await FindByConditionAsync<TEntity>(x => x.RequestNumber == requestNumber, cancellationToken),
            description,
            descriptionAr,
            timeFrom,
            timeTo,
            neighborhood
        );

    /// <summary>
    /// A consumptive event held on separate days stores each period in <see cref="Consumptive.ConsumptiveDates"/>,
    /// so the portal range runs from the earliest start to the latest end across them, and the days inside that
    /// range not covered by any period are sent as the event's excluded dates.
    /// </summary>
    private async Task<PortalEventDetails> FromConsumptiveAsync(
        string requestNumber,
        CancellationToken cancellationToken
    )
    {
        var consumptive = await serviceProvider
            .GetRequiredService<IGenericRepository<Consumptive>>()
            .FindByConditionAsync(
                x => x.RequestNumber == requestNumber,
                query => query.Include(x => x.ConsumptiveDates),
                cancellationToken
            );

        var details = Describe(
            consumptive,
            x => x.Description,
            x => x.DescriptionAr,
            x => x.TimeFrom,
            x => x.TimeTo,
            x => x.Neighborhood
        );

        if (consumptive?.IsEventHeldOnSeparateDays != true || consumptive.ConsumptiveDates.Count == 0)
            return details;

        var dateFrom = consumptive.ConsumptiveDates.Min(x => x.IssueDateGregorian);
        var dateTo = consumptive.ConsumptiveDates.Max(x => x.DueDateGregorian);

        return details with
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            ExcludedDates = GetExcludedDates(consumptive.ConsumptiveDates, dateFrom, dateTo),
        };
    }

    /// <summary>
    /// الأيام الواقعة بين بداية ونهاية الفعالية التي لا تقام فيها - مفصولة بفاصلة
    /// </summary>
    private static string? GetExcludedDates(
        IEnumerable<ConsumptiveDates> periods,
        DateTime dateFrom,
        DateTime dateTo
    )
    {
        var heldDays = periods
            .SelectMany(period =>
                Enumerable
                    .Range(0, Math.Max(0, (period.DueDateGregorian.Date - period.IssueDateGregorian.Date).Days + 1))
                    .Select(offset => period.IssueDateGregorian.Date.AddDays(offset))
            )
            .ToHashSet();

        var excludedDays = Enumerable
            .Range(0, (dateTo.Date - dateFrom.Date).Days + 1)
            .Select(offset => dateFrom.Date.AddDays(offset))
            .Where(day => !heldDays.Contains(day))
            .Select(day => day.ToString(ExcludedDateFormat, CultureInfo.InvariantCulture))
            .ToList();

        return excludedDays.Count == 0 ? null : string.Join(",", excludedDays);
    }

    private static PortalEventDetails Describe<TEntity>(
        TEntity? entity,
        Func<TEntity, string?> description,
        Func<TEntity, string?> descriptionAr,
        Func<TEntity, TimeOnly?> timeFrom,
        Func<TEntity, TimeOnly?> timeTo,
        Func<TEntity, string?>? neighborhood = null
    )
        where TEntity : class =>
        entity is null
            ? PortalEventDetails.Empty
            : new PortalEventDetails(description(entity), descriptionAr(entity), timeFrom(entity), timeTo(entity))
            {
                Neighborhood = neighborhood?.Invoke(entity),
            };

    private Task<TEntity> FindByConditionAsync<TEntity>(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken
    )
        where TEntity : class =>
        serviceProvider
            .GetRequiredService<IGenericRepository<TEntity>>()
            .FindByConditionAsync(filter, cancellationToken);

    private async Task<List<string>> TransferManyAsync(List<ServicesCalender> calenderDocs, CalenderDocType docType)
    {
        var docIds = calenderDocs.Where(x => x.DocType == docType).Select(x => x.DocId).ToList();

        if (docIds.Count == 0)
            return [];

        var portalDocIds = await fileUploadService.TransferToPortal(docIds);

        return portalDocIds.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
    }

    private async Task PostAsync(
        string endpoint,
        string apiKey,
        object model,
        string subject,
        CancellationToken cancellationToken
    )
    {
        var serializedObj = JsonConvert.SerializeObject(
            model,
            new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() }
        );

        using var httpClient = httpClientFactory.CreateClient();
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(serializedObj, Encoding.UTF8, "application/json"),
        };
        httpRequest.Headers.Add(ApiKeyHeaderName, apiKey);

        var response = await httpClient.SendAsync(httpRequest, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception($"{subject}: {response.StatusCode} - {responseBody}");
    }

    private (string Endpoint, string ApiKey) ReadPortalConfiguration()
    {
        var endpoint = configuration["PortalEventConfiguration:Endpoint"];

        if (string.IsNullOrWhiteSpace(endpoint))
            throw new Exception("PortalEventConfiguration:Endpoint is not configured.");

        var apiKey = configuration["PortalEventConfiguration:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new Exception("PortalEventConfiguration:ApiKey is not configured.");

        return (endpoint.TrimEnd('/'), apiKey);
    }
}
