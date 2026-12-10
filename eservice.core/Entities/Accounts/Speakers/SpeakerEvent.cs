using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Master;
using Core.Entities;

namespace core.Entities.Accounts.Speakers;

[Table(nameof(SpeakerEvent), Schema = nameof(Accounts))]
public sealed class SpeakerEvent : TransactionEntityBase
{
    public int FKSpeakerId { get; set; }

    /// <summary>
    /// القسم
    /// </summary>
    public int FKEconomicSectionId { get; set; }

    /// <summary>
    /// المجموعة
    /// </summary>
    public int FKClassificationGroupId { get; set; }

    /// <summary>
    ///الفئة
    /// </summary>
    public int FKCategoryId { get; set; }

    /// <summary>
    /// اسم الفعالية
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// نوع الفعالية
    /// </summary>
    public int FKServiceId { get; set; }

    /// <summary>
    /// دولة انعقاد الفعالية
    /// </summary>
    public int FkCountryId { get; set; }

    /// <summary>
    ///  موعد اقامة الفعالية
    /// </summary>
    public DateTime IssueDate { get; set; }

    /// <summary>
    ///  وصف الفعالية
    /// </summary>
    [StringLength(1000)]
    public string Description { get; set; }

    [ForeignKey(nameof(FKSpeakerId))]
    public Speaker Speaker { get; set; }

    [ForeignKey(nameof(FKEconomicSectionId))]
    public EconomicSection EconomicSection { get; set; }

    [ForeignKey(nameof(FKClassificationGroupId))]
    public ClassificationGroup ClassificationGroup { get; set; }

    [ForeignKey(nameof(FKCategoryId))]
    public Category Category { get; set; }

    [ForeignKey(nameof(FkCountryId))]
    public LookUp Country { get; set; }

    [ForeignKey(nameof(FKServiceId))]
    public Service Service { get; set; }
}
