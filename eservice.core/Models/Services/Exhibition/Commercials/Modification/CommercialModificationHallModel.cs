using Core.Entities;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Models.Services.Exhibition.Commercials.Modification;

public class CommercialModificationHallModel : TransactionEntityBaseWithoutReleations
{
    public int? CommercialModificationId { get; set; }
    public int? FKHallId { get; set; }
    public HallModel Hall { get; set; }
}
