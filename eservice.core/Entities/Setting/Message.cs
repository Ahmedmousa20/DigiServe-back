using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Setting;

[Table("Message", Schema = "Setting")]
public class Message : NotIdentityTransactionEntityBase
{
    [MaxLength(250)]
    [Required]
    public string Code { get; set; }
    public string SmsText { get; set; }
    public string EmailText { get; set; }

    [MaxLength(250)]
    public string MessageType { get; set; }
    public string? MessageParams { get; set; }
    public bool IsActive { get; set; }
}
