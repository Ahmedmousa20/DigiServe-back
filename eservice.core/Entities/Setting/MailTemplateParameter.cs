using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Lookup;

namespace core.Entities.Setting;

[Table("MailTemplateParameter", Schema = "Setting")]
public class MailTemplateParameter
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [ForeignKey(nameof(MessageType))]
    public int? MessageTypeId { get; set; }

    public virtual MessageType? MessageType { get; set; }

    [MaxLength(500)]
    public string? ParameterName { get; set; }

    [MaxLength(500)]
    public string? ParameterNameDescription { get; set; }
}
