using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Master;

namespace core.Entities.NoteTemplate;

[Table(nameof(NoteTemplate), Schema = nameof(Lookup))]
public sealed class NoteTemplate : TransactionEntityBase, IEntityMarker
{
    public NoteTemplate() { }

    [StringLength(100)]
    public string TitleAr { get; set; }

    [StringLength(100)]
    public string TitleEn { get; set; }

    [StringLength(1000)]
    public string Content { get; set; }

    public int ServiceId { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service Service { get; set; }
}
