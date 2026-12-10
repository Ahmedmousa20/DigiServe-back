using core.Models.Admin.Lookup;

namespace core.Models.Services.Summit;

public class SummitTargetEntitiesModel
{
    /// <summary>
    /// الجهات المستهدفه للمشاركه فى المعرض
    /// </summary>
    public int? FkTargetEntity { get; set; }
    public LookupModel? TargetEntity { get; set; }
}
