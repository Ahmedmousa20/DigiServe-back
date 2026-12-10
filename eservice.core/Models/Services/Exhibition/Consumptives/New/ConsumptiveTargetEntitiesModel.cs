using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Consumptives.New;

public class ConsumptiveTargetEntitiesModel
{
    /// <summary>
    /// الجهات المستهدفه للمشاركه فى المعرض
    /// </summary>
    public int FkTargetEntity { get; set; }
    public int? FKConsumptiveId { get; set; }
    public LookupModel TargetEntity { get; set; }
}
