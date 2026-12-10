using Core.Entities;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Models.Services.Exhibition.Consumptives.Modification;

public class ConsumptiveModificationHallModel : TransactionEntityBaseWithoutReleations
{
    public int? ConsumptiveModificationId { get; set; }
    public int? FKHallId { get; set; }
    public HallModel Hall { get; set; }
}
