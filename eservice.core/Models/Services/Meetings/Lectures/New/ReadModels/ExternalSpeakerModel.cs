namespace core.Models.Services.Meetings.Lectures.New.ReadModels;

public class ExternalSpeakerModel
{
    public int? Id { get; set; }
    public int? InternalSpeakerId { get; set; }
    public string? RequestNumber { get; set; }
    public int? LectureId { get; set; }
    public string? FullNameAr { get; set; } = default!;
    public string? NationalityAr { get; set; } = default!;
    public string? NationalityEn { get; set; } = default!;
    public string? Nationality { get; set; } = default!;

    public string? FullNameEn { get; set; }
    public string? Email { get; set; }
    public string? countryCodeNumber { get; set; }
    public string? CountryNameAr { get; set; }
    public string? CountryNameEn { get; set; }
    public string? CountryName { get; set; }
    public int? FkNationalityId { get; set; }
    public int? FkDocumentTypeId { get; set; }
    public string? DocumentTypeAr { get; set; }
    public string? DocumentTypeEn { get; set; }
    public int? FkCountryId { get; set; }
    public string? DocumentNumber { get; set; }
    public bool IsExternalSpeaker { get; set; } = false;
    public string? PhoneNumber { get; set; }
}
