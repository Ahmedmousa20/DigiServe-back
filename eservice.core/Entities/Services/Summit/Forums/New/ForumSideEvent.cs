using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumSideEvent), Schema = nameof(Summit))]
public class ForumSideEvent : SummitSideEvent
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
