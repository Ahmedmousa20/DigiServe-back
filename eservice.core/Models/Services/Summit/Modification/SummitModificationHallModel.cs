using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities;

namespace core.Models.Services.Summit.Modification;

public class SummitModificationHallModel : TransactionEntityBaseWithoutReleations
{
    public int? FKHallId { get; set; }
    public HallModel Hall { get; set; }
}
