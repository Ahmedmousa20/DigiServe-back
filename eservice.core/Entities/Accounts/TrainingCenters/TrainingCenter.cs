using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Accounts.TrainingCenters;

/// <summary>
/// معاهد و مراكز تدريب
/// </summary>
[Table(nameof(TrainingCenter), Schema = nameof(Accounts))]
public sealed class TrainingCenter : TransactionEntityBase
{
    public int FkLinkedAccountId { get; set; }

    #region step1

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

    #endregion

    #region step2
    /// <summary>
    /// رقم المبني
    /// </summary>
    [StringLength(250)]
    public string? BuildingNumber { get; set; }

    /// <summary>
    ///  الرمز البريدي
    /// </summary>
    [StringLength(250)]
    public string? PostalCode { get; set; }

    /// <summary>
    /// الحي
    /// </summary>
    [StringLength(250)]
    public string? District { get; set; }

    /// <summary>
    /// الشارع
    /// </summary>
    [StringLength(250)]
    public string? Street { get; set; }

    /// <summary>
    /// المدينة
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// الرقم الفرعي
    /// </summary>
    [StringLength(250)]
    public string? SubNumber { get; set; }

    /// <summary>
    /// العنوان المختصر
    /// </summary>
    [StringLength(250)]
    public string ShortAddress { get; set; }
    #endregion

    #region step3

    /// <summary>
    /// الموقع الالكتروني
    /// </summary>
    [StringLength(1024)]
    public string? WebsiteUrl { get; set; }
    #endregion

    #region step4
    /// <summary>
    /// البريد الالكتروني للجهه
    /// </summary>
    [StringLength(250)]
    public string? Email { get; set; }

    #endregion

    /// <summary>
    /// التعهد والموافقة بالشروط والاحكام
    /// </summary>
    public bool RulesAndConditionsAcceptance { get; set; }

    [ForeignKey(nameof(FkLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }
}
