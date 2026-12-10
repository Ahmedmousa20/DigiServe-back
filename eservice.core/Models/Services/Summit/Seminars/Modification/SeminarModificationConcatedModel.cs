using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Seminars.Modification;

public class SeminarModificationConcatedModel : SummitModificationConcatedModel
{
    public SummitModificationModifiyToggelModel SummitModifyToggle { get; set; }
    public SummitModificationPlaceModel SummitPlace { get; set; }
    public SummitDateModel SummitDate { get; set; }
    public SummitReasonModificationModel SummitModifyReason { get; set; }
    public SummitDetailsModel SummitDetails { get; set; }
    public List<SeminarModificationHallModel> Halls { get; set; }
}
