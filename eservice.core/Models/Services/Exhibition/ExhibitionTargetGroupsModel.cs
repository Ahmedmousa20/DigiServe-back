using Core.Entities;
using core.Models.Admin.Lookup;

namespace core.Models.services.Exhibition.Informatives;

public class ExhibitionTargetGroupsModel : TransactionEntityBaseWithoutReleations
{
    public int FkTargetGroup { get; set; }
    public int FkServiceId { get; set; }
    public LookupModel TargetGroup { get; set; }
}
