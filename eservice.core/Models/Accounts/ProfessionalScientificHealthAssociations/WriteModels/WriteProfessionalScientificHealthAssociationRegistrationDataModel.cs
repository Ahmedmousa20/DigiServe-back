using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;

public class WriteProfessionalScientificHealthAssociationRegistrationDataModel
{
    public int? EntityTypeId { get; set; }

    public int? SubTypeId { get; set; }

    /// <summary>
    /// الرقم الموحد للمنشأة
    /// </summary>
    public string? UnionNumber { get; set; }

    /// <summary>
    /// نوع النشاط التجاري
    /// </summary>
    [StringLength(250)]
    public string? CommercialActivityType { get; set; }

    /// <summary>
    /// مصدر السجل التجاري
    /// </summary>
    [StringLength(250)]
    public string? SourceOfCommercialLicense { get; set; }

    /// <summary>
    /// اسم الجمعية الرسمي المسجل.
    /// </summary>
    public string AssociationName { get; set; } = null!;

    /// <summary>
    /// تاريخ بداية سجل الجمعية.
    /// </summary>
    public DateTime RegistryStartDate { get; set; }

    /// <summary>
    /// تاريخ نهاية سجل الجمعية.
    /// </summary>
    public DateTime RegistryEndDate { get; set; }

    /// <summary>
    /// نوع الجمعية مثل مهنية أو علمية أو صحية.
    /// </summary>
    public string AssociationType { get; set; }

    /// <summary>
    /// اسم المالك أو المدير التنفيذي للجمعية.
    /// </summary>
    public string OwnerOrExecutiveManagerName { get; set; } = null!;

    /// <summary>
    /// رقم الهوية أو الإقامة للمالك أو المدير التنفيذي.
    /// </summary>
    public string IdentityNumber { get; set; } = null!;

    /// <summary>
    /// الاسم الترويجي للجمعية.
    /// </summary>
    public string PromotionalName { get; set; } = null!;

    /// <summary>
    /// رقم رخصة بلدي الخاصة بالجمعية.
    /// </summary>
    public string? BaladyLicenseNumber { get; set; } = null!;

    /// <summary>
    /// رقم الترخيص  الجمعيه.
    /// </summary>
    public string LicenseNumber { get; set; } = null!;

    /// <summary>
    ///  ترخيص الجمعية او قرار انشاء الجمعية.
    /// </summary>
    public string LicenseAttachmentDocId { get; set; } = null!;
}
