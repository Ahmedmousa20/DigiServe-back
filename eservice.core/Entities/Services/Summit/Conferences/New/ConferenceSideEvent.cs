using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Conferences.New;

[Table(nameof(ConferenceSideEvent), Schema = nameof(Summit))]
public class ConferenceSideEvent : SummitSideEvent
{
    public int FKConferenceId { get; set; }

    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }
}
