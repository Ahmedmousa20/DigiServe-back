using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Meetings;

public abstract class MeetingMediaCoverageLevel : TransactionEntityBase
{
    public int FkMediaCoverageLevelId { get; set; }

    [ForeignKey(nameof(FkMediaCoverageLevelId))]
    public LookUp MediaCoverageLevel { get; set; }
}
