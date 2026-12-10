using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Commercials;

public class CommercialMediaCoverageLevelModel
{
    public int FkMediaCoverageLevel { get; set; }
    public int? FKCommercialId { get; set; }
    public LookupModel MediaCoverageLevel { get; set; }
}
