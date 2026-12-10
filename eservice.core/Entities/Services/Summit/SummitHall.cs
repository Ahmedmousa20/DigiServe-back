using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Summit;

public class SummitHall : TransactionEntityBase
{
    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
