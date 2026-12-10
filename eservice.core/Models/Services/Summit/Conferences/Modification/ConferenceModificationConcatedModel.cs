using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Conferences.Modification;

public class ConferenceModificationConcatedModel : SummitModificationConcatedModel, IModelMarker
{
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }
    public SummitModificationModifiyToggelModel SummitModifyToggle { get; set; }
    public SummitModificationPlaceModel SummitPlace { get; set; }
    public SummitDateModel SummitDate { get; set; }
    public SummitReasonModificationModel SummitModifyReason { get; set; }
    public SummitDetailsModel SummitDetails { get; set; }
    public core.Entities.Services.Summit.Conferences.New.Conference Conference { get; set; }
    public List<ConferenceModificationHallModel> Halls { get; set; }
}
