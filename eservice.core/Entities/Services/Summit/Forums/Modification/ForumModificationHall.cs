using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Summit.Forums.Modification;

[Table(nameof(ForumModificationHall), Schema = nameof(Summit))]
public sealed class ForumModificationHall : TransactionEntityBase
{
    public int ForumModificationId { get; set; }
    public ForumModification ForumModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
