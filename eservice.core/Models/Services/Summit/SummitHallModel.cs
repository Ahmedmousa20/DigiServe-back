using Core.Entities;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Models.services.Summit;

public class SummitHallModel : TransactionEntityBaseWithoutReleations
{
    public int? FKHallId { get; set; }
    public HallModel Hall { get; set; }
}
