using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(InformativeHall), Schema = nameof(Exhibition))]
public sealed class InformativeHall : TransactionEntityBase
{
    public int FKHallId { get; set; }
    public int FKInformativeId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKInformativeId))]
    public Informative Informative { get; set; }
}
