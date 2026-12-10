using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

[Table(nameof(HallService), Schema = nameof(Accounts))]
public sealed class HallService : TransactionEntityBase
{
    [StringLength(100)]
    public string Name { get; set; }

    public double Price { get; set; }

    public bool IsActive { get; set; }

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
