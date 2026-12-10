using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.Forums.New;

namespace core.Entities.Services.Summit.Forums.Modification;

/// <summary>
/// Represents an edit request for an Forum Summit,
/// capturing modification reasons, confirmations, and updated venue details.
/// </summary>
[Table(nameof(ForumModification), Schema = nameof(Summit))]
public class ForumModification : EditedSummitRequest
{

    /// <summary>
    /// The identifier of the related Forum exhibition entity.
    /// </summary>
    public int FKForumId { get; set; }
    /// <summary>
    /// The Forum Summit associated with this modification request.
    /// </summary>
    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }

    public ICollection<ForumModificationHall> Halls { get; set; } = new List<ForumModificationHall>();
}
