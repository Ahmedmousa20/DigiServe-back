using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Conferences.New;

[Table(nameof(ConferenceTargetEntities), Schema = nameof(Summit))]
public class ConferenceTargetEntities : SummitTargetEntities
{
    public int FKConferenceId { get; set; }

    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }
}
