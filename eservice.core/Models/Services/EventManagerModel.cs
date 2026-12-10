using core.Models.Admin.Lookup;
using Core.Entities;
using Core.Entities.Admin.Setting;
using Core.Entities.Auth;

namespace core.Models.services;

public sealed class EventManagerModel : TransactionEntityBase
{
    public int FKUserProfileId { get; set; }

    /// <summary>
    ///  نوع الوثيقة
    /// </summary>
    public int FKDocumentTypeId { get; set; }

    /// <summary>
    ///  رقم الوثيقة
    /// </summary>
    public string DocumentNumber { get; set; }


    /// <summary>
    ///  اسم الوثيقة
    /// </summary>
    public string DocumentName { get; set; }

    /// <summary>
    ///  الاسم باللغة العربية
    /// </summary>
    public string FullNameAr { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    public string FullNameEn { get; set; }

    /// <summary>
    /// النوع
    /// </summary>
    public int FKGanderId { get; set; }

    /// <summary>
    /// الجنسية
    /// </summary>
    public int FKNationalityId { get; set; }

    /// <summary>
    /// رقم الهاتف
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// رقم هاتف بديل
    /// </summary>
    public string ReplacementPhoneNumber { get; set; }

    /// <summary>
    ///  البريد الالكتروني
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    ///  مستوي التعليم
    /// </summary>
    public int FKEducationLevelId { get; set; }

    public LookupModel DocumentType { get; set; }

    public LookupModel Nationality { get; set; }

    public LookupModel EducationLevel { get; set; }

    public EnumValue Gander { get; set; }

    public UserProfile UserProfile { get; set; }
}
