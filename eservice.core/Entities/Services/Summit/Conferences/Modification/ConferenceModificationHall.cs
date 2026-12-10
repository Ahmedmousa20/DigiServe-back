using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Summit.Conferences.Modification;

[Table(nameof(ConferenceModificationHall), Schema = nameof(Summit))]
public sealed class ConferenceModificationHall : TransactionEntityBase
{
    public int ConferenceModificationId { get; set; }
    public ConferenceModification ConferenceModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
