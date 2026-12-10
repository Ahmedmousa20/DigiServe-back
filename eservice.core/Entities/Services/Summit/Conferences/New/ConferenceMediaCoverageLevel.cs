using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Conferences.New;

[Table(nameof(ConferenceMediaCoverageLevel), Schema = nameof(Summit))]
public class ConferenceMediaCoverageLevel : SummitMediaCoverageLevel
{
    public int FKConferenceId { get; set; }

    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }
}
