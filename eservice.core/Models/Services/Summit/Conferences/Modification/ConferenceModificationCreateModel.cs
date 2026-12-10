using core.Models.Services.Summit.Modification;
namespace core.Models.Services.Summit.Conferences.Modification;

public class ConferenceModificationCreateModel : SummitModificationCreateModel
{
    public int? FKConferenceId { get; set; } = default!;
}
