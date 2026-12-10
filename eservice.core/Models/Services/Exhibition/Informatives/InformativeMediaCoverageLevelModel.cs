using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Informatives;

public class InformativeMediaCoverageLevelModel
{
    public int FkMediaCoverageLevel { get; set; }
    public int? FKInformativeId { get; set; }
    public LookupModel? MediaCoverageLevel { get; set; }
}
