using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Lookup;

[Table("SubLookup", Schema = "Lookup")]
public class SubLookup : TransactionEntityBase, IEntityMarker
{
    public string? SubLookupAr { get; set; }
    public string? SubLookupEn { get; set; }
    public bool IsActive { get; set; }

    [ForeignKey(nameof(LookUp))]
    public int FkLookupId { get; set; }
}
