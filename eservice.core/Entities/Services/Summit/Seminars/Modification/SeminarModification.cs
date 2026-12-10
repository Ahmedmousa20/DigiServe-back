using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.Seminars.New;

namespace core.Entities.Services.Summit.Seminars.Modification;

/// <summary>
/// Represents an edit request for an Seminar Summit,
/// capturing modification reasons, confirmations, and updated venue details.
/// </summary>
[Table(nameof(SeminarModification), Schema = nameof(Summit))]
public class SeminarModification : EditedSummitRequest
{
    /// <summary>
    /// The identifier of the related Seminar Summit entity.
    /// </summary>
    public int FKSeminarId { get; set; }
    /// <summary>
    /// The Commercial exhibition associated with this modification request.
    /// </summary>
    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }

    public ICollection<SeminarModificationHall> Halls { get; set; } = new List<SeminarModificationHall>();
}
