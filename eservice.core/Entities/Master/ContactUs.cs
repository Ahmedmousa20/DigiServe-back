using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Master;

[Table("ContactUs", Schema = "Master")]
public class ContactUs : TransactionEntityBase
{
    public int FkLookupId { get; set; }
    public LookUp LookUp { get; set; }
    public string ContactReason { get; set; }
}
