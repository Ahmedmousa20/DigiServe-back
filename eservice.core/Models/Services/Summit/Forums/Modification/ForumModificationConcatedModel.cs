using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Forums.Modification;

public class ForumModificationConcatedModel : SummitModificationConcatedModel
{
    public SummitModificationModifiyToggelModel SummitModifyToggle { get; set; }
    public SummitModificationPlaceModel SummitPlace { get; set; }
    public SummitDateModel SummitDate { get; set; }
    public SummitReasonModificationModel SummitModifyReason { get; set; }
    public SummitDetailsModel SummitDetails { get; set; }
    public core.Entities.Services.Summit.Forums.New.Forum Forum { get; set; }
    public List<ForumModificationHallModel> Halls { get; set; }
}
