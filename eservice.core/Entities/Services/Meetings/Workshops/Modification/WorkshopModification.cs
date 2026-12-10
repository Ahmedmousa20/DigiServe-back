using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Workshops.Modification;

[Table("Workshop_Modification", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class WorkshopModification : MeetingRequestModification, IModelMarker
{
    public WorkshopModification() { }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }

    public ICollection<WorkshopModificationHall>? WorkshopModificationHalls { get; set; } =
        new List<WorkshopModificationHall>();

    [ForeignKey(nameof(Workshop))]
    public int FkWorkshopId { get; set; }
    public Workshop Workshop { get; set; }
}
