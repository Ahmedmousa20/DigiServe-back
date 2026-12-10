using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Lookup;
using Core.Entities;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;

namespace core.Entities.Services;

[Table(nameof(EventManager), Schema = nameof(Services))]
public class EventManager : TransactionEntityBase
{
    [ForeignKey(nameof(UserProfile))]
    public int FKUserProfileId { get; set; }

    /// <summary>
    ///  نوع الوثيقة
    /// </summary>
    [ForeignKey(nameof(DocumentType))]
    public int FKDocumentTypeId { get; set; }

    /// <summary>
    ///  رقم الوثيقة
    /// </summary>
    [StringLength(50)]
    public string DocumentNumber { get; set; }

    /// <summary>
    ///  الاسم باللغة العربية
    /// </summary>
    [StringLength(250)]
    public string FullNameAr { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    [StringLength(250)]
    public string FullNameEn { get; set; }

    /// <summary>
    /// النوع
    /// </summary>
    [ForeignKey(nameof(Gander))]
    public int FKGanderId { get; set; }

    /// <summary>
    /// الجنسية
    /// </summary>
    [ForeignKey(nameof(Nationality))]
    public int FKNationalityId { get; set; }

    /// <summary>
    /// رقم الهاتف
    /// </summary>
    [StringLength(30)]
    public string PhoneNumber { get; set; }

    /// <summary>
    /// رقم هاتف بديل
    /// </summary>
    [StringLength(30)]
    public string ReplacementPhoneNumber { get; set; }

    /// <summary>
    ///  البريد الالكتروني
    /// </summary>
    [StringLength(100)]
    public string Email { get; set; }

    /// <summary>
    ///  مستوي التعليم
    /// </summary>
    [ForeignKey(nameof(EducationLevel))]
    public int FKEducationLevelId { get; set; }

    public LookUp DocumentType { get; set; }

    public LookUp Nationality { get; set; }

    public LookUp EducationLevel { get; set; }

    public EnumValue Gander { get; set; }

    public UserProfile UserProfile { get; set; }
}
