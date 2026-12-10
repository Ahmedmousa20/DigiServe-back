using core.Models.Admin.Lookup;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Exhibition;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.Exhibition.Modification;
using core.Models.Services.RequestActionLogs;
using Core.Models.Setting;

namespace core.Models.Services.Exhibition.Informatives.Modification;

public class InformativeModificationConcatedModel : IModelMarker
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
    public int? FKInformativeId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }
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
    public string? ParentApplicationNumber { get; set; }
    public int? LocationId { get; set; }
    public string? LocationNameAr { get; set; }
    public string? LocationNameEn { get; set; }
    public long LicenceNumber { get; set; } = 0;
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }
    public SubLookupModel CityObject { get; set; }
    public LookupModel RegionObject { get; set; }
    public EnumValueModel LocationCategory { get; set; }

    public InformativeModificationModifiyToggelModel InformativeModifyToggle { get; set; }
    public InformativeModificationPlaceModel InformativePlace { get; set; }
    public InformativeDateModel InformativeDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel InformativeModifyReason { get; set; }
    public InformativeDetailsModel Informative { get; set; }
    public ApplicantInboxRequestModel? Inbox { get; set; }
    public InvoiceModel? Invoice { get; set; }
    public List<RequestActionLogModel> RequestActionLogs { get; set; }
    public List<InformativeModificationHallModel> Halls { get; set; }
}
