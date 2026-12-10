using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Summit.AccompanyingCommercials.Modification;

[Table(nameof(AccompanyingCommercialModificationHall), Schema = nameof(Summit))]
public sealed class AccompanyingCommercialModificationHall : TransactionEntityBase
{
    public int AccompanyingCommercialModificationId { get; set; }
    public AccompanyingCommercialModification AccompanyingCommercialModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
