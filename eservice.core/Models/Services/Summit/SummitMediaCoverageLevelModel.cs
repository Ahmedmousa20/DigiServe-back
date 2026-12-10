using core.Models.Admin.Lookup;

namespace core.Models.Services.Summit;

public class SummitMediaCoverageLevelModel
{
    public int? FkMediaCoverageLevel { get; set; }
    public LookupModel? MediaCoverageLevel { get; set; }
}
