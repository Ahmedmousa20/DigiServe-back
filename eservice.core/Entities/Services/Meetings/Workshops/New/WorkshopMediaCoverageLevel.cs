using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Meetings.Workshops.New;

[Table(nameof(WorkshopMediaCoverageLevel), Schema = nameof(Meetings))]
public sealed class WorkshopMediaCoverageLevel : MeetingMediaCoverageLevel
{
    public int FKWorkshopId { get; set; }

    [ForeignKey(nameof(FKWorkshopId))]
    public Workshop Workshop { get; set; }
}
