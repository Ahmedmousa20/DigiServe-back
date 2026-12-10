using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Seminars.Modification;

public class SeminarModificationCreateModel : SummitModificationCreateModel
{
    public int? FKSeminarId { get; set; } = default!;
    public SummitModificationModifiyToggelModel SeminarModifyToggle { get; set; }
    public SeminarModificationPlaceModel SeminarPlace { get; set; }
    public SummitDateModel SeminarDate { get; set; }
    public SummitReasonModificationModel SeminarModifyReason { get; set; }
    public SummitDetailsModel? SummitDetails { get; set; }
}
