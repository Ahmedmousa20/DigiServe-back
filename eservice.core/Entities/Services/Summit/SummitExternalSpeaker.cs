using Core.Entities;

namespace core.Entities.Services.Summit;

public class SummitExternalSpeaker : TransactionEntityBase
{
    public string ParentRequestNumber { get; set; }

    /// <summary>
    /// الاسم الكامل
    /// </summary>
    public string? FullName { get; set; }

    public string? FirstName { get; set; }
    public string? SecondName { get; set; }
    public string? ThirdName { get; set; }
    public string? LastName { get; set; }

    /// <summary>
    /// "نوع الوثيقة -- "اصبح نوع البطاقه
    /// </summary>
    public string? DocumentType { get; set; }

    /// <summary>
    /// " رقم الوثيقة -- "اصبح رقم الاقامة |الهويه
    /// </summary>
    public string? DocumentNumber { get; set; }

    /// <summary>
    /// الجنسية
    /// </summary>
    public string? Nationality { get; set; }

    /// <summary>
    /// بلد الإقامة
    /// </summary>
    public string? CountryOfResidence { get; set; }

    /// <summary>
    /// رمز الدولة
    /// </summary>
    public string? CountryCode { get; set; }

    ///// <summary>
    /////  الجنس
    ///// </summary>
    public string? Gender { get; set; }

    public string? DateOfBirthHijri { get; set; }
    public string? AcademicQualifications { get; set; }
    public string? Workplace { get; set; }
    public string? JobTitle { get; set; }
    public string? PhoneNumber { get; set; }
    public string? MobileNumber { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Street { get; set; }
    public string? BuildingNumber { get; set; }
    public string? PostalCode { get; set; }
    public string? AdditionalNumber { get; set; }
    public string? Notes { get; set; }
    public string? Email { get; set; }
    public string? Twitter { get; set; }
    public string? Facebook { get; set; }
    public string? OtherSocialMedia { get; set; }
}
