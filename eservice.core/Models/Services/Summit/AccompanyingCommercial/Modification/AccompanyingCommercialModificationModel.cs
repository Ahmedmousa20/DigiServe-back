using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.AccompanyingCommercials.Modification;

//: ExhibitionModificationRequestModel
public class AccompanyingCommercialModificationModel : SummitModificationModel
{
    public int? FKAccompanyingCommercialId { get; set; } = default!;
    public SummitModificationModifiyToggelModel AccompanyingCommercialModifiyToggel { get; set; }
    public SummitModificationPlaceModel SummitModificationPlace { get; set; }
    public SummitDateModel AccompanyingCommercialDate { get; set; }
}
