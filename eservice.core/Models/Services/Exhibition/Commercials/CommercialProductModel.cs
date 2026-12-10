namespace core.Models.Services.Exhibition.Commercials;

public class CommercialProductModel
{
    /// <summary>
    /// نوع المنتج
    /// </summary>
    public string ProductType { get; set; }

    /// <summary>
    /// نسبه المشاركه
    /// </summary>
    public string ParticipationRate { get; set; }
    public int? FKCommercialId { get; set; }
}
