namespace core.Models.Accounts.Speakers.WriteModels;

public class WriteSpeakerEventModel
{
    public int Id { get; set; }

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
    public string Description { get; set; }
}
