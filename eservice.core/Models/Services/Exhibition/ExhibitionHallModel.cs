using Core.Entities;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Models.services.Exhibition;

public class ExhibitionHallModel : TransactionEntityBaseWithoutReleations
{
    public int? FKHallId { get; set; }
    public HallModel Hall { get; set; }
}
