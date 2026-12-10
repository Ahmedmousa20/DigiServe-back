using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumInternalSpeaker), Schema = nameof(Summit))]
public class ForumInternalSpeaker : SummitInternalSpeaker
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
