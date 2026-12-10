using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Forums.New;

[Table(nameof(ForumTargetEntities), Schema = nameof(Summit))]
public class ForumTargetEntities : SummitTargetEntities
{
    public int FKForumId { get; set; }

    [ForeignKey(nameof(FKForumId))]
    public Forum Forum { get; set; }
}
