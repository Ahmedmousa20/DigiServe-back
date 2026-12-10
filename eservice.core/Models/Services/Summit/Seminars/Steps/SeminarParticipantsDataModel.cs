using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Seminars.New.Steps;

public class SeminarParticipantsDataModel : SummitParticipantsDataModel
{
    public ICollection<SummitSponsorsModel> SummitSponsors { get; set; } = new List<SummitSponsorsModel>();

    //public ICollection<SummitSideEventModel> SeminarSideEvent { get; set; } = new List<SummitSideEventModel>();
    public ICollection<SummitTargetEntitiesModel> SummitTargetEntities { get; set; } =
        new List<SummitTargetEntitiesModel>();
}
