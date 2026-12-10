using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Services.Meetings;

namespace core.Entities.Master;

[Table("Service", Schema = "Master")]
public class Service : NotIdentityTransactionEntityBase
{
    [StringLength(250)]
    public string? NameAr { get; set; }

    [StringLength(250)]
    public string? Name { get; set; }

    [StringLength(4000)]
    public string? DescriptionAr { get; set; }

    [StringLength(4000)]
    public string? Description { get; set; }

    [StringLength(1500)]
    public string? Icon { get; set; }

    public bool IsActive { get; set; } = true;

    // 🔹 Self relationship (main → subservice)
    public int? ParentServiceId { get; set; }

    [ForeignKey(nameof(ParentServiceId))]
    public Service? ParentService { get; set; }

    public ICollection<Service>? SubServices { get; set; } = new List<Service>();

    // 🔹 Many-to-many via join table
    public ICollection<ServiceEntityType>? ServiceEntityTypes { get; set; } = new List<ServiceEntityType>();

    public ICollection<MeetingRequest> MeetingRequests { get; set; } = new List<MeetingRequest>();
}
