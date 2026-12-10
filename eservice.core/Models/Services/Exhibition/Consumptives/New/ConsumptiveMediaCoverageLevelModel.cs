using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Consumptives.New;

public class ConsumptiveMediaCoverageLevelModel
{
    public int FkMediaCoverageLevel { get; set; }
    public int? FKConsumptiveId { get; set; }
    public LookupModel MediaCoverageLevel { get; set; }
}
