using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Seminars.Modification;

//: ExhibitionModificationRequestModel
public class SeminarModificationModel : SummitModificationModel
{
    public int? FKSeminarId { get; set; } = default!;
    public SummitModificationModifiyToggelModel SeminarModifiyToggel { get; set; }
    public SeminarModificationPlaceModel SeminarModificationPlace { get; set; }
    public SummitDateModel SeminarDate { get; set; }
}
