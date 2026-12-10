using System.ComponentModel.DataAnnotations;

namespace core.Models.services;

public sealed record CreateOrUpdateEventManagerModel : IModelMarker
{
    public int Id { get; set; }

    /// <summary>
    ///  نوع الوثيقة
    /// </summary>
    public int FKDocumentTypeId { get; set; }

    /// <summary>
    ///  رقم الوثيقة
    /// </summary>
    public string DocumentNumber { get; set; }

    /// <summary>
    ///  الاسم باللغة العربية
    /// </summary>
    public string FullNameAr { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    [StringLength(250)]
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
}
