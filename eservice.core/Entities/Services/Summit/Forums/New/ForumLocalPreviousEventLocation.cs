using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumLocalPreviousEventLocation), Schema = nameof(Summit))]
public class ForumLocalPreviousEventLocation : SummitLocalPreviousEventLocation
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
