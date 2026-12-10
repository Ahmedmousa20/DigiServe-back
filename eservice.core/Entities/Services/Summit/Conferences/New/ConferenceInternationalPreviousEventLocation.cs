using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Conferences.New;

[Table(nameof(ConferenceInternationalPreviousEventLocation), Schema = nameof(Summit))]
public class ConferenceInternationalPreviousEventLocation : SummitInternationalPreviousEventLocation
{
    public int FKConferenceId { get; set; }

    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }
}
