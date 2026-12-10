using static core.Enum.Enum;

namespace core.Models.Portal;

/// <summary>
/// جسم الطلب المرسل إلى بوابة سيجا الإلكترونية عند إصدار رخصة الفعالية
/// Body of POST api/event/eservice on the SCEGA admin API. The document ids carried by
/// <see cref="Poster"/>, <see cref="EventVideo"/> and <see cref="EventImages"/> are the ids the
/// portal file server assigned after the attachments were transferred to it - not our own ids.
/// </summary>
public sealed class AddPortalEventModel
{
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public string? Description { get; set; }
    public string? DescriptionAr { get; set; }
    public DateTime? EventDateFrom { get; set; }
    public DateTime? EventDateTo { get; set; }
    public string? ExcludedDates { get; set; }
    public TimeSpan? EventStartTime { get; set; }
    public TimeSpan? EventEndTime { get; set; }
    /// <summary>
    /// اسم المقر في الموقع الدائم، ونوع الموقع (خيمة / مكان مفتوح ...) في الموقع المؤقت
    /// </summary>
    public string? EventLocation { get; set; }
    public string? EventLocationAr { get; set; }

    /// <summary>
    /// Tells the portal what <see cref="EventLocation"/> holds: true = the venue name of a permanent site,
    /// false = the category of a temporary site. Null when the request has no location category.
    /// </summary>
    public bool? IsPermanentLocation { get; set; }
    public string? Longitude { get; set; }
    public string? Latitude { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsHomeShow { get; set; } = false;
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? Neighborhood { get; set; }
    public int? FkEventTypeId { get; set; }
    public int? FkSubServiceId { get; set; }
    public int? FkStatusId { get; set; }
    public DateTime? EventStatusDate { get; set; }
    public string? Poster { get; set; }
    public string? EventVideo { get; set; }
    public List<string> EventImages { get; set; } = [];
    public string? RequestNumber { get; set; }
    public string ServiceNameAr { get; set; }

    public string ServiceNameEn { get; set; }

    public ApplicationProcessType RequestType { get; set; }
}
