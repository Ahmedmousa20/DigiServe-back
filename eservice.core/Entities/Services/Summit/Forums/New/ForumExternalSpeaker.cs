using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumExternalSpeaker), Schema = nameof(Summit))]
public class ForumExternalSpeaker : SummitExternalSpeaker
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
