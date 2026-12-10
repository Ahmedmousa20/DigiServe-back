using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition;

public class ExhibitionMediaCoverageLevel : TransactionEntityBase
{
    /// <summary>
    ///  مستوى التغطيه الاعلامي
    /// </summary>
    public int FkMediaCoverageLevel { get; set; }

    [ForeignKey(nameof(FkMediaCoverageLevel))]
    public LookUp MediaCoverageLevel { get; set; }
}
