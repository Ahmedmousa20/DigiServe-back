using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

[Table(nameof(HallFeature), Schema = nameof(Accounts))]
public sealed class HallFeature : TransactionEntityBase
{
    /// <summary>
    /// اسم الميزة
    /// </summary>
    public string Name { get; set; }

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
