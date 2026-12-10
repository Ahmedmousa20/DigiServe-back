using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Informatives.Modification;

public sealed class InformativeModificationHall : TransactionEntityBase
{
    public int InformativeModificationId { get; set; }
    public InformativeModification InformativeModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
