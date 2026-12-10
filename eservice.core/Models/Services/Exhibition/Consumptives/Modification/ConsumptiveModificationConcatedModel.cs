using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using core.Models.Services.RequestActionLogs;
using Core.Models.Setting;

namespace core.Models.Services.Exhibition.Consumptives.Modification;

public class ConsumptiveModificationConcatedModel : IModelMarker
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;
    public string? ShortName { get; set; } = default!;
    public string? ServiceNameAr { get; set; } = default!;
    public string? ServiceNameEn { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? AssigneeName { get; set; } = default!;
    public string? AssigneeNameAr { get; set; } = default!;
    public int? FKConsumptiveId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? AttendeesNumber { get; set; }
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;
    public bool? IsModificationRequestNumber { get; set; }
    public bool? IsFeesNonRefundable { get; set; }
    public bool? IsCorrectInfo { get; set; }
    public bool? IsTermsAndConditions { get; set; }
    public decimal? EventVenueSpace { get; set; }
    public int? NumberRegions { get; set; }
    public decimal? AmountOfRentedSpace { get; set; }
    public string? LocationDescription { get; set; }
    public string? WorkplanDocId { get; set; }
    public string? BokkEventLocationDocId { get; set; }

    /// <summary>
    /// هل تعقد الفعاله فى ايام منفصله؟
    /// </summary>
    public bool? IsEventHeldOnSeparateDays { get; set; }

    /// <summary>
    /// اجمالى عدد الايام
    /// </summary>
    public int? TotalDays { get; set; }
    public string? ParentApplicationNumber { get; set; }
    public int? LocationId { get; set; }
    public string? LocationNameAr { get; set; }
    public string? LocationNameEn { get; set; }

    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }
    public SubLookupModel CityObject { get; set; }
    public LookupModel RegionObject { get; set; }
    public EnumValueModel LocationCategory { get; set; }

    public ConsumptiveModificationModifiyToggelModel ConsumptiveModifyToggle { get; set; }
    public ConsumptiveModificationPlaceModel ConsumptivePlace { get; set; }
    public ConsumptiveDateModel ConsumptiveDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel ConsumptiveModifyReason { get; set; }
    public ConsumptiveDetailsModel Consumptive { get; set; }
    public ApplicantInboxRequestModel? Inbox { get; set; }
    public InvoiceModel? Invoice { get; set; }
    public List<RequestActionLogModel> RequestActionLogs { get; set; }
    public List<ConsumptiveModificationHallModel> Halls { get; set; }
}
