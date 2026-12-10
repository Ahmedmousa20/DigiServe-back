using Core.Entities;

namespace core.Entities.Services.Summit;

public class SummitSponsors : TransactionEntityBase
{
    /// <summary>
    /// اسم الراعي
    /// </summary>
    public string SponsorName { get; set; }

    /// <summary>
    /// فئه الرعايه
    /// </summary>
    public string SponsorshipCategory { get; set; }
}
