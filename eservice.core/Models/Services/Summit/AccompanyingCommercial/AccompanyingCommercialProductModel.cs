namespace core.Models.Services.Summit.AccompanyingCommercial;

public class AccompanyingCommercialProductModel
{
    /// <summary>
    /// نوع المنتج
    /// </summary>
    public string ProductType { get; set; }

    /// <summary>
    /// نسبه المشاركه
    /// </summary>
    public string ParticipationRate { get; set; }
    public int? FKAccompanyingCommercialId { get; set; }
}
