using System.ComponentModel.DataAnnotations;

namespace core.Models.NoteTemplate;

public sealed class NoteTemplateModel : IModelMarker
{
    [StringLength(100)]
    public string TitleAr { get; set; }

    [StringLength(100)]
    public string TitleEn { get; set; }

    [StringLength(1000)]
    public string Content { get; set; }

    public int ServiceId { get; set; }
}
