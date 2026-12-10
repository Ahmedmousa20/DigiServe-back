using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.Speakers.WriteModels;

public class WriteSpeakerModel : IModelMarker
{
    public int Id { get; set; }

    public int? EntityTypeId { get; set; }

    public int? SubTypeId { get; set; }

    [StringLength(250)]
    public string FullNameAr { get; set; }

    [StringLength(250)]
    public string FullNameEn { get; set; }

    /// <summary>
    /// رقم بطاقة الاحوال
    /// </summary>
    [StringLength(250)]
    public string SSN { get; set; }

    /// <summary>
    /// تاريخ الميلاد
    /// </summary>
    public DateTime BirthDate { get; set; }

    /// <summary>
    /// الجنسية بالعربية
    /// </summary>
    public int FkNationalityId { get; set; }

    /// <summary>
    ///  الجنس
    /// </summary>
    public int? FkGenderId { get; set; }

    /// <summary>
    /// مستوي التعليم
    /// </summary>
    public int? FkEducationLevelId { get; set; }

    /// <summary>
    ///  البريد الالكتروني
    /// </summary>
    public string Email { get; set; }
    public bool IsEmailVerified { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public int? FkCityId { get; set; }

    /// <summary>
    /// المنطقة
    /// </summary>
    public int? FkRegionId { get; set; }

    /// <summary>
    /// بلد الاقامة
    /// </summary>
    public int FkResidenceCountryId { get; set; }

    /// <summary>
    ///  رمز الدولة
    /// </summary>
    [StringLength(5)]
    public string CountryCode { get; set; }

    /// <summary>
    ///  التخصص
    /// </summary>
    public string Speciality { get; set; }

    /// <summary>
    /// الصورة الشخصية
    /// </summary>
    public string? PersonalPhotoId { get; set; }

    /// <summary>
    /// نبذة تعريفية
    /// </summary>
    [StringLength(250)]
    public string Bio { get; set; }

    /// <summary>
    /// سجل تجاري او وثيقة تثبت ترخيص المهنة
    /// </summary>
    public string? LicenseDocId { get; set; }

    /// <summary>
    /// رقم الهاتف
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// هل سبق وتم المشاركة بفعاليات سابقة
    /// </summary>
    public bool HasOldActivitiesAsSpeaker { get; set; }

    public bool RulesAndTermsAcceptance { get; set; }

    public List<WriteSpeakerEventModel> SpeakerEvents { get; set; }
}
