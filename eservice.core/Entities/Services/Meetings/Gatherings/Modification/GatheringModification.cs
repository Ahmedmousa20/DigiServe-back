using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Meetings.Gatherings.New;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Gatherings.Modification;

[Table("Gathering_Modification", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class GatheringModification : MeetingRequestModification, IModelMarker
{
    public GatheringModification() { }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }

    [ForeignKey(nameof(Gathering))]
    public int FkGatheringId { get; set; }

    public ICollection<GatheringModificationHall>? GatheringModificationHalls { get; set; } =
        new List<GatheringModificationHall>();

    public Gathering Gathering { get; set; }
}
