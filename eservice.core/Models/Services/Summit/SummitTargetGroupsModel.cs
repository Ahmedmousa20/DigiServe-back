using Core.Entities;
using core.Models.Admin.Lookup;

namespace core.Models.services.Summit;

public class SummitTargetGroupsModel : TransactionEntityBaseWithoutReleations
{
    public int? FkTargetGroup { get; set; }
    public int? FkServiceId { get; set; }
    public LookupModel? TargetGroup { get; set; }
}
