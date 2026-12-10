using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Accounts.Speakers;

[Table(nameof(Speaker), Schema = nameof(Accounts))]
public sealed class Speaker : TransactionEntityBase
{
    public int FkLinkedAccountId { get; set; }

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

    /// <summary>
    /// هل سبق وتم المشاركة بفعاليات سابقة
    /// </summary>
    public bool RulesAndTermsAcceptance { get; set; }

    [ForeignKey(nameof(FkNationalityId))]
    public LookUp Nationality { get; set; }

    [ForeignKey(nameof(FkEducationLevelId))]
    public LookUp? EducationLevel { get; set; }

    [ForeignKey(nameof(FkGenderId))]
    public LookUp? Gender { get; set; }

    [ForeignKey(nameof(FkLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }

    [ForeignKey(nameof(FkRegionId))]
    public LookUp? Region { get; set; }

    [ForeignKey(nameof(FkResidenceCountryId))]
    public LookUp? ResidenceCountry { get; set; }

    [ForeignKey(nameof(FkCityId))]
    public LookUp? City { get; set; }

    public ICollection<SpeakerEvent> SpeakerEvents { get; set; } = new List<SpeakerEvent>();
}
