using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.AccompanyingConsumptives.Modification;

//: ExhibitionModificationRequestModel
public class AccompanyingConsumptiveModificationModel : SummitModificationModel
{
    public int? FKAccompanyingConsumptiveId { get; set; } = default!;
    public SummitModificationModifiyToggelModel AccompanyingConsumptiveModifiyToggel { get; set; }
    public SummitModificationPlaceModel SummitModificationPlace { get; set; }
    public SummitDateModel AccompanyingConsumptiveDate { get; set; }
}
