using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities;

[Table("LogFieldsTranslation", Schema = "Log")]
public class LogFieldsTranslation
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Key]
    public int Id { get; set; }

    [StringLength(128)]
    public string? TableName { get; set; }

    [StringLength(128)]
    public string? ColumnName { get; set; }
    public string? FieldNameAr { get; set; }
    public string? FieldNameEn { get; set; }
}
