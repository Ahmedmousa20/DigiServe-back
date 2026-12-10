using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialSponsors), Schema = nameof(Exhibition))]
public class CommercialSponsors : TransactionEntityBase
{
    /// <summary>
    /// اسم الراعي
    /// </summary>
    public string SponsorName { get; set; }

    /// <summary>
    /// فئه الرعايه
    /// </summary>
    public string SponsorshipCategory { get; set; }
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
