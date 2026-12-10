namespace core.Models.Services.Exhibition.Commercials;

public class CommercialSponsorsModel
{
    /// <summary>
    /// اسم الراعي
    /// </summary>
    public string SponsorName { get; set; }

    /// <summary>
    /// فئه الرعايه
    /// </summary>
    public string SponsorshipCategory { get; set; }
    public int? FKCommercialId { get; set; }
}
