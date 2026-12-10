using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Exhibition.Consumptives.New;

namespace core.Entities.Services.Exhibition.Consumptives.Modification;

/// <summary>
/// Represents an edit request for an Consumptive exhibition,
/// capturing modification reasons, confirmations, and updated venue details.
/// </summary>
[Table(nameof(ConsumptiveModification), Schema = nameof(Exhibition))]
public class ConsumptiveModification : EditedExhibitionRequest
{
    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string? IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }
    public string ShortName { get; set; }

    /// <summary>
    /// The reason for requesting the modification to the Consumptive exhibition.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public string? EditReason { get; set; }

    /// <summary>
    /// Additional notes or comments related to the modification request.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Indicates whether the applicant acknowledges that the fees are non-refundable.
    /// (Captured in the second step of the workflow.)
    /// </summary>
    public bool? IsFeesNonRefundable { get; set; }

    /// <summary>
    /// Indicates whether the applicant confirms that all provided information is correct.
    /// (Captured in the second step of the workflow.)
    /// </summary>
    public bool? IsCorrectInfo { get; set; }

    /// <summary>
    /// Indicates whether the applicant agrees to the terms and conditions.
    /// (Captured in the second step of the workflow.)
    /// </summary>
    public bool? IsTermsAndConditions { get; set; }

    /// <summary>
    /// The starting time of the Consumptive exhibition event.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public TimeOnly TimeFrom { get; set; }

    /// <summary>
    /// The ending time of the Consumptive exhibition event.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public TimeOnly TimeTo { get; set; }

    /// <summary>
    /// The neighborhood where the event venue is located.
    /// </summary>
    public string? Neighborhood { get; set; }

    /// <summary>
    /// The street address of the event venue.
    /// </summary>
    public string? Street { get; set; }

    //public string? ServiceNameAr { get; set; } = default!;
    //public string? ServiceNameEn { get; set; } = default!;

    /// <summary>
    /// A detailed description of the event venue location.
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    /// A map or navigation link (e.g., Google Maps URL) for the event venue location.
    /// </summary>
    public string? LocationLink { get; set; }

    /// <summary>
    /// The total area of the event venue space.
    /// </summary>
    public decimal? EventVenueSpace { get; set; }

    /// <summary>
    /// The amount of space rented within the event venue.
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }

    /// <summary>
    /// The number of display areas (booths, stands, etc.) available in the event venue.
    /// </summary>
    public int? NumberOfDisplayAreas { get; set; }

    /// <summary>
    /// The identifier of the related Consumptive exhibition entity.
    /// </summary>
    public int FKConsumptiveId { get; set; }

    /// <summary>
    ///  المخطط الهندسي للفعالية
    /// </summary>
    public string? EventLayoutDocId { get; set; }

    /// <summary>
    ///  مرفق عدم ممانعة البلدية / ترخيص بلدي
    /// </summary>
    public string? MunicipalLicenseDocId { get; set; }

    /// <summary>
    /// خطة العمل
    /// </summary>
    public string? WorkplanDocId { get; set; }

    /// <summary>
    /// حجز موقع الفعالية
    /// </summary>
    public string? BokkEventLocationDocId { get; set; }

    /// <summary>
    /// المخطط العام للفعالية
    /// </summary>
    public string? GeneralEventPlanDocId { get; set; }
    public bool IsDateChanged { get; set; } = false;
    public bool IsPlaceChanged { get; set; } = false;

    /// <summary>
    /// هل تعقد الفعاله فى ايام منفصله؟
    /// </summary>
    public bool? IsEventHeldOnSeparateDays { get; set; }

    /// <summary>
    /// اجمالى عدد الايام
    /// </summary>
    public int? TotalDays { get; set; }

    /// <summary>
    ///  اجمالى الرسوم المدفوعه
    /// </summary>
    public string? TotalPaymentValue { get; set; }

    /// <summary>
    /// The Consumptive exhibition associated with this modification request.
    /// </summary>
    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }

    public ICollection<ConsumptiveModificationHall> Halls { get; set; } = new List<ConsumptiveModificationHall>();
    public ICollection<ConsumptiveModificationDates> ConsumptiveDates { get; set; } =
        new List<ConsumptiveModificationDates>();
}
