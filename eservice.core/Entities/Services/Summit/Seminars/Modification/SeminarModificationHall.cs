using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Summit.Seminars.Modification;

[Table(nameof(SeminarModificationHall), Schema = nameof(Summit))]
public sealed class SeminarModificationHall : TransactionEntityBase
{
    public int SeminarModificationId { get; set; }
    public SeminarModification SeminarModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
