using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit;

public class SummitMediaCoverageLevel : TransactionEntityBase
{
    /// <summary>
    ///  مستوى التغطيه الاعلامي
    /// </summary>
    public int FkMediaCoverageLevel { get; set; }

    [ForeignKey(nameof(FkMediaCoverageLevel))]
    public LookUp MediaCoverageLevel { get; set; }
}
