using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Meetings.Gatherings.New;

[Table(nameof(GatheringMediaCoverageLevel), Schema = nameof(Meetings))]
public sealed class GatheringMediaCoverageLevel : MeetingMediaCoverageLevel
{
    public int FKGatheringId { get; set; }

    [ForeignKey(nameof(FKGatheringId))]
    public Gathering Gathering { get; set; }
}
