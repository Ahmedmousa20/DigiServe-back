using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumMediaCoverageLevel), Schema = nameof(Summit))]
public class ForumMediaCoverageLevel : SummitMediaCoverageLevel
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
