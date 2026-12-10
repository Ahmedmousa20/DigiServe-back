using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialHall), Schema = nameof(Exhibition))]
public class CommercialHall : TransactionEntityBase
{
    public int FKHallId { get; set; }
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
