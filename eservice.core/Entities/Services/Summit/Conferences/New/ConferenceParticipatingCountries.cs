using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Conferences.New;

[Table(nameof(ConferenceParticipatingCountries), Schema = nameof(Summit))]
public class ConferenceParticipatingCountries : SummitParticipatingCountries
{
    public int FKConferenceId { get; set; }

    [ForeignKey(nameof(FKConferenceId))]
    public Conference Conference { get; set; }
}
