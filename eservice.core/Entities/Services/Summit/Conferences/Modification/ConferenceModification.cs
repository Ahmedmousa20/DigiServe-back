using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.Conferences.New;

namespace core.Entities.Services.Summit.Conferences.Modification;

/// <summary>
/// Represents an edit request for an Conference Summit,
/// capturing modification reasons, confirmations, and updated venue details.
/// </summary>
[Table(nameof(ConferenceModification), Schema = nameof(Summit))]
public class ConferenceModification : EditedSummitRequest
{
    /// <summary>
    /// The identifier of the related Conference Summit entity.
    /// </summary>
    public int FKConferenceId { get; set; }
    /// <summary>
    /// The Conference Summit associated with this modification request.
    /// </summary>
    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }

    public ICollection<ConferenceModificationHall> Halls { get; set; } = new List<ConferenceModificationHall>();
}
