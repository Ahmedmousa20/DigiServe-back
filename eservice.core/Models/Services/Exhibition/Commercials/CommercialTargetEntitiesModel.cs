using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Commercials;

public class CommercialTargetEntitiesModel
{
    /// <summary>
    /// الجهات المستهدفه للمشاركه فى المعرض
    /// </summary>
    public int FkTargetEntity { get; set; }
    public int? FKCommercialId { get; set; }
    public LookupModel TargetEntity { get; set; }
}
