using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Commercials.Modification;

[Table(nameof(CommercialModificationHall), Schema = nameof(Exhibition))]
public sealed class CommercialModificationHall : TransactionEntityBase
{
    public int CommercialModificationId { get; set; }
    public CommercialModification CommercialModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
