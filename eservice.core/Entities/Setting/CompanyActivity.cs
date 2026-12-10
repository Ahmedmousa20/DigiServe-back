using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Setting;

[Table("CompanyActivity", Schema = "Setting")]
public class CompanyActivity : TransactionEntityBase
{
    public string ExternalActivityId { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public int? EntityTypeId { get; set; }
    public EntityType? EntityType { get; set; }
}
