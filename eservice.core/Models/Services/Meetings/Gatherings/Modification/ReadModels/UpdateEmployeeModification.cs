//namespace core.Models.Services.Meetings.Gatherings.Modification.ReadModels;

//public sealed class UpdateEmployeeModification
//{
//    // --- Date props (Gregorian/Hijri + times) ---
//    public DateTime? IssueDateGregorian { get; set; }
//    public DateTime? DueDateGregorian { get; set; }
//    public string? IssueDateHijri { get; set; }
//    public string? DueDateHijri { get; set; }
//    public TimeOnly? IssueAppointment { get; set; }
//    public TimeOnly? DueAppointment { get; set; }

//    // --- Permanent venue (IDs) ---
//    public int? FKRegionId { get; set; }
//    public int? FKCityId { get; set; }
//    public int? FKLocationCategoryId { get; set; }
//    public int? FKLocationId { get; set; }
//    public int? LocationNameId { get; set; }

//    public double? DisplayAreasCount { get; set; }
//    public double? EventLocationArea { get; set; }
//    public double? RentedArea { get; set; }

//    // --- Halls ---
//    public List<int> HallIds { get; set; } = new();
//    public int? HallIdToAdd { get; set; }

//    // --- Temporary venue (text fields) ---
//    public string? RegionText { get; set; }
//    public string? CityText { get; set; }
//    public string? DistrictText { get; set; }
//    public string? StreetText { get; set; }
//    public string? PlaceDescription { get; set; }
//    public string? GeoLink { get; set; }

//    // --- Misc ---
//    public double? NumberRegions { get; set; }
//    public string? CityAr { get; set; }
//    public string? CityEn { get; set; }
//    public string? HostPlaceAr { get; set; }
//    public string? HostPlaceEn { get; set; }
//    public string? EntityShortName { get; set; }
//    public string? EntityNameAr { get; set; }
//    public string? EntityNameEn { get; set; }

//    // --- Files (optional) ---
//    public string? MunicipalApprovalUrl { get; set; }
//    public string? EngineeringPlanUrl { get; set; }

//    // --- Location type (UI) ---
//    public int? LocationTypeId { get; set; }
//    public string? LocationTypeName { get; set; }
//    public bool? IsPermanent { get; set; }
//}
