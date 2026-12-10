using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Conferences.New;

[Table(nameof(ConferenceLocalPreviousEventLocation), Schema = nameof(Summit))]
public class ConferenceLocalPreviousEventLocation : SummitLocalPreviousEventLocation
{
    public int FKConferenceId { get; set; }

    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }
}
