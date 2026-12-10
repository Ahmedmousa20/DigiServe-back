using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Conferences.Modification;

//: ExhibitionModificationRequestModel
public class ConferenceModificationModel : SummitModificationModel
{
    public int? FKConferenceId { get; set; } = default!;
    public SummitModificationModifiyToggelModel ConferenceModifiyToggle { get; set; }
    public ConferenceModificationPlaceModel ConferenceModificationPlace { get; set; }
    public SummitDateModel ConferenceDate { get; set; }
}
