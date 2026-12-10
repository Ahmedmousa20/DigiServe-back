using Core.Entities;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Models.Services.Exhibition.Informatives.Modification;

public class InformativeModificationHallModel : TransactionEntityBaseWithoutReleations
{
    public int? InformativeModificationId { get; set; }
    public int? FKHallId { get; set; }
    public HallModel Hall { get; set; }
}
