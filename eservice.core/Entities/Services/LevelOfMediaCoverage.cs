using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services;

/// <summary>
/// مستوي التغطية الاعلامي
/// </summary>
[Table(nameof(LevelOfMediaCoverage), Schema = nameof(Services))]
public class LevelOfMediaCoverage : TransactionEntityBase
{
    [StringLength(100)]
    public string NameAr { get; set; }

    [StringLength(100)]
    public string NameEn { get; set; }

    public ICollection<Meetings.Workshops.New.WorkshopMediaCoverageLevel> WorkshopLevelOfMmediaCoverage { get; set; } =
        new List<Meetings.Workshops.New.WorkshopMediaCoverageLevel>();
}
