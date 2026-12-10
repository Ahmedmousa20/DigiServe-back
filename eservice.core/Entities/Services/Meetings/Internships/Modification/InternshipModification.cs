using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Meetings.Internships.New;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services.Meetings.Internships.Modification;

[Table("Internship_Modification", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public sealed class InternshipModification : MeetingRequestModification, IModelMarker
{
    public InternshipModification() { }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }
    public int FkInternshipId { get; set; }

    public ICollection<InternshipModificationHall>? InternshipModificationHalls { get; set; } =
        new List<InternshipModificationHall>();

    [ForeignKey(nameof(FkInternshipId))]
    public Internship Internship { get; set; }
}
