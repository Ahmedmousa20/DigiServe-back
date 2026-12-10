namespace core.Models.Accounts.Profiles;

public sealed class SpeakerMainData
{
    public string? SpeakerFullNameAr { get; set; }
    public string? SpeakerFullNameEn { get; set; }
    public string? SpeakerSSN { get; set; }
    public DateTime SpeakerBirthDate { get; set; }
    public int SpeakerFkNationalityId { get; set; }
    public int? SpeakerFkGenderId { get; set; }
    public string? SpeakerGenderName { get; set; }
    public string? SpeakerGenderNameAr { get; set; }
    public int? SpeakerFkEducationLevelId { get; set; }
    public string? SpeakerEmail { get; set; }
    public string? SpeakerEducationLevel { get; set; }
    public string? SpeakerEducationLevelAr { get; set; }
    public string? SpeakerCity { get; set; }
    public string? SpeakerCityAr { get; set; }
    public string? SpeakerNationality { get; set; }
    public string? SpeakerNationalityAr { get; set; }
    public string? speakerCountryOfResidence { get; set; }
    public string? speakerCountryOfResidenceAr { get; set; }
    public string? speakerRegion { get; set; }
    public string? speakerRegionAr { get; set; }
    public bool SpeakerIsEmailVerified { get; set; }
    public int? SpeakerFkCityId { get; set; }
    public int? SpeakerFkRegionId { get; set; }
    public int SpeakerFkResidenceCountryId { get; set; }
    public string? SpeakerCountryCode { get; set; }
    public string? SpeakerSpeciality { get; set; }
    public string? SpeakerPersonalPhotoId { get; set; }
    public string? SpeakerBio { get; set; }
    public string? SpeakerLicenseDocId { get; set; }
    public string? SpeakerPhone { get; set; }
    public bool SpeakerHasOldActivitiesAsSpeaker { get; set; }
    public bool SpeakerRulesAndTermsAcceptance { get; set; }
}
