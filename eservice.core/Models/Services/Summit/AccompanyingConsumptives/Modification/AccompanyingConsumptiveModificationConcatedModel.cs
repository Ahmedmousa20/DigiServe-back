using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.AccompanyingConsumptives.Modification;

public class AccompanyingConsumptiveModificationConcatedModel : SummitModificationConcatedModel, IModelMarker
{
    public SummitModificationModifiyToggelModel SummitModifyToggle { get; set; }
    public SummitModificationPlaceModel SummitModificationPlace { get; set; }
    public SummitDateModel SummitDate { get; set; }
    public SummitReasonModificationModel SummitModifyReason { get; set; }
    public SummitDetailsModel SummitDetails { get; set; }
    public List<AccompanyingConsumptiveModificationHallModel> Halls { get; set; }
}
