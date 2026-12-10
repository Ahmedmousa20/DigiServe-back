using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public sealed class TouristAccommodationInfo
{
    [JsonPropertyName("ownerIdNo")]
    public string? OwnerIdNo { get; set; }

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    [JsonPropertyName("commercialRecordNo")]
    public string? CommercialRecordNo { get; set; }

    [JsonPropertyName("licenseNo")]
    public string? LicenseNo { get; set; }

    [JsonPropertyName("licenseType")]
    public string? LicenseType { get; set; }

    [JsonPropertyName("licenseStatus")]
    public string? LicenseStatus { get; set; }

    [JsonPropertyName("accommodationType")]
    public string? AccommodationType { get; set; }

    [JsonPropertyName("isClassified")]
    public string? IsClassified { get; set; }

    [JsonPropertyName("classificationName")]
    public string? ClassificationName { get; set; }

    [JsonPropertyName("accommodationName")]
    public string? AccommodationName { get; set; }

    [JsonPropertyName("owner")]
    public string? Owner { get; set; }

    [JsonPropertyName("licenseIssueDate")]
    public DateInfoSaudiMinistryTourismModel? LicenseIssueDate { get; set; }

    [JsonPropertyName("licenseExpiryDate")]
    public DateInfoSaudiMinistryTourismModel? LicenseExpiryDate { get; set; }

    [JsonPropertyName("classificationDate")]
    public DateInfoSaudiMinistryTourismModel? ClassificationDate { get; set; }

    [JsonPropertyName("classificationExpiryDate")]
    public DateInfoSaudiMinistryTourismModel? ClassificationExpiryDate { get; set; }

    [JsonPropertyName("address")]
    public AddressInfoSaudiMinistryTourismModel? Address { get; set; }

    [JsonPropertyName("countryName")]
    public CountryNameInfoSaudiaMinistryTourismModel? CountryName { get; set; }

    [JsonPropertyName("mobile")]
    public string? Mobile { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    //public GetCapabilitiesHeadquarterModel MapToHeadQuarterModel()
    //{
    //    return new()
    //    {
    //        RegionNumber = this.Address?.Region,
    //        RegionName = this.Address?.District,
    //        CEOName = this.Owner,
    //        AccommodationName = this.AccommodationName,
    //        AccommodationType = this.AccommodationType,
    //        Address = this.Address.Address,
    //        BuildingNumber = this.Address.BuildingNo,
    //        Gender = this.Gender,
    //        ClassificationName = this.ClassificationName,
    //        DueLicenseGregorianDate = DateTime.Parse(this.LicenseExpiryDate.GregorianDate),
    //        IssueLicenseGregorianDate = DateTime.Parse(this.LicenseIssueDate.GregorianDate),
    //        DueTourismLicanceGregorianDate = DateTime.Parse(this.ClassificationExpiryDate.GregorianDate),
    //        IssueTourismLicanceGregorianDate = DateTime.Parse(this.ClassificationDate.GregorianDate),
    //        DueLicenseHijriDate = DateTime.Parse(this.LicenseExpiryDate.HijriDate),
    //        IssueLicenseHijriDate = DateTime.Parse(this.LicenseIssueDate.HijriDate),
    //        DueTourismLicanceHijriDate = DateTime.Parse(this.ClassificationExpiryDate.GregorianDate),
    //        IssueTourismLicanceHijriDate = DateTime.Parse(this.ClassificationDate.GregorianDate),
    //        LicenseNumber = this.LicenseNo,
    //        SSN = this.OwnerIdNo,
    //        Mobile = this.Mobile,
    //        Phone = this.Phone,
    //        PostalCode = this.Address?.ZipCode,
    //        UnionNumber = this.CommercialRecordNo,
    //        IsClassified = this.IsClassified,
    //        Email = this.Email,
    //        LicenseStatus = this.LicenseStatus,
    //        LicenseType = this.LicenseType,
    //        Street = this.Address?.StreetName,
    //    };
    //}

    //public Action<CapabilitiesHeadquarter> CompleteCapabilitiesHeadquarterInformatin =>
    //    (quarter) =>
    //    {
    //        quarter.NameAr = this.AccommodationName;
    //        quarter.StarsName = this.ClassificationName;
    //        quarter.IssueLicenseDate = DateTime.Parse(this.LicenseIssueDate.GregorianDate);
    //        quarter.DueTourismLicanceDate = DateTime.Parse(this.ClassificationExpiryDate.GregorianDate);
    //        quarter.IssueTourismLicanceDate = DateTime.Parse(this.ClassificationDate.GregorianDate);
    //        quarter.SSN = this.OwnerIdNo;
    //        quarter.PhoneNumber = this.Phone;
    //        quarter.PostalCode = this.Address?.ZipCode;
    //        quarter.Email = this.Email;
    //        quarter.RegionNumber = this.Address?.Region;
    //        quarter.RegionName = this.Address?.District;
    //        quarter.Address = this.Address.Address;
    //        quarter.BuildingNumber = this.Address.BuildingNo;
    //        quarter.Street = this.Address?.StreetName;
    //    };
}

public sealed class TouristAccommodationInfoItemMinistryTourismModel
{
    [JsonPropertyName("TouristAccommodationInfo")]
    public List<TouristAccommodationInfo> TouristAccommodationInformations { get; set; } = new();
}
