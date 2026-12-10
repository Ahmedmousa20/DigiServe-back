using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("MessageType", Schema = "Lookup")]
public class MessageType : TransactionEntityBase
{
    [StringLength(20)]
    [Required]
    public string MessageCode { get; set; }

    [StringLength(250)]
    [Required]
    public string MessageTypeE { get; set; }

    [StringLength(250)]
    public string MessageTypeAr { get; set; }

    public bool IsActive { get; set; }
}
