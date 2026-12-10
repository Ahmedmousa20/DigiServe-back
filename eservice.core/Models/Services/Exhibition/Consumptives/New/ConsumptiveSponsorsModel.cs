namespace core.Models.Services.Exhibition.Consumptives.New;

public class ConsumptiveSponsorsModel
{
    /// <summary>
    /// اسم الراعي
    /// </summary>
    public string SponsorName { get; set; }

    /// <summary>
    /// فئه الرعايه
    /// </summary>
    public string SponsorshipCategory { get; set; }
    public int? FKConsumptiveId { get; set; }
}
