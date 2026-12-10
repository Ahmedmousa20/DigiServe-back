using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumInternationalPreviousEventLocation), Schema = nameof(Summit))]
public class ForumInternationalPreviousEventLocation : SummitInternationalPreviousEventLocation
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
