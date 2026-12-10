using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Lookup;
using Newtonsoft.Json;

namespace Core.Entities.Setting;

[Table("MailTemplate", Schema = "Setting")]
public class MailTemplate : TransactionEntityBase
{
    [Required, MaxLength(500)]
    public string Address { get; set; }

    [Required, MaxLength(500)]
    public string AddressAr { get; set; }

    [ForeignKey(nameof(MessageType))]
    public int FkMessageTypeId { get; set; }
    public MessageType? MessageType { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }

    [MaxLength(1000)]
    public string DescriptionAr { get; set; }

    public bool IsActive { get; set; }
}
