using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.AccompanyingCommercials.Modification;

public class AccompanyingCommercialModificationConcatedModel : SummitModificationConcatedModel, IModelMarker
{
    public SummitModificationModifiyToggelModel SummitModifyToggle { get; set; }
    public SummitModificationPlaceModel SummitPlace { get; set; }
    public SummitDateModel SummitDate { get; set; }
    public SummitReasonModificationModel SummitModifyReason { get; set; }
    public SummitDetailsModel SummitDetails { get; set; }
    public List<AccompanyingCommercialModificationHallModel> Halls { get; set; }
}
