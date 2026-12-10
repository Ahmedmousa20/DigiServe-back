using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("EventType", Schema = "Lookup")]
public class EventType : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string EventTypeE { get; set; }

    [StringLength(250)]
    public string EventTypeAr { get; set; }

    public bool IsActive { get; set; }
}
