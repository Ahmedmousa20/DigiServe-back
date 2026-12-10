namespace core.Models.Admin.Master;

public class ServiceModel : IModelMarker
{
    public int Id { get; set; }
    public string? NameAr { get; set; }
    public string? Name { get; set; }
    public string? DescriptionAr { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public string? Icon { get; set; }

    public int? ParentServiceId { get; set; }
    public string? ParentServiceName { get; set; }

    // Navigation
    public ICollection<ServiceModel>? SubServices { get; set; } = new List<ServiceModel>();
    public ICollection<ServiceEntityTypeModel>? ServiceEntityTypes { get; set; } = new List<ServiceEntityTypeModel>();

    // Audit
    public DateTime CreationDate { get; set; }
    public int? CreationUserId { get; set; }
    public DateTime? LastUpdateDate { get; set; }
    public int? LastUpdateUserId { get; set; }
}
