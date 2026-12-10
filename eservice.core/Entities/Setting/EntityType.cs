using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Master;

namespace core.Entities.Setting;

[Table("EntityTypes", Schema = "Setting")]
public class EntityType : NotIdentityTransactionEntityBase
{
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string Link { get; set; }
    public bool IsActive { get; set; }
    public int? ParentEntityTypeId { get; set; }

    [ForeignKey(nameof(ParentEntityTypeId))]
    public ICollection<EntityType>? ParentEntityType { get; set; } = new List<EntityType>();

    // Reverse navigation (EntityType / Services)
    public ICollection<ServiceEntityType>? ServiceEntityTypes { get; set; } = new List<ServiceEntityType>();
    public ICollection<CompanyActivity> CompanyActivities { get; set; } = new List<CompanyActivity>();
    public ICollection<SupportService>? SupportService { get; set; } = new List<SupportService>();
}
