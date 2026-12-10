using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveSponsors), Schema = nameof(Exhibition))]
public class ConsumptiveSponsors : TransactionEntityBase
{
    /// <summary>
    /// اسم الراعي
    /// </summary>
    public string SponsorName { get; set; }

    /// <summary>
    /// فئه الرعايه
    /// </summary>
    public string SponsorshipCategory { get; set; }
    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
