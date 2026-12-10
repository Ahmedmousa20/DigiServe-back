using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Auth;
using Core.Entities.Auth;
using core.Entities.Master;

namespace core.Entities.Lookup;

[Table("Lookup", Schema = "Lookup")]
public class LookUp : TransactionEntityBase, IEntityMarker
{
    public string? LookupAr { get; set; }
    public string? LookupEn { get; set; }
    public bool IsActive { get; set; }

    [ForeignKey(nameof(LookupType))]
    public int FkLookupTypeId { get; set; }

    public virtual LookupType? LookupType { get; set; }

    [ForeignKey("FkLookupId")]
    public virtual ICollection<ContactUs> ContactUs { get; set; } = new HashSet<ContactUs>();
    public virtual ICollection<UserProfile> ProfileForJobs { get; set; } = new HashSet<UserProfile>();
    public virtual ICollection<UserProfile> ProfileForDepartments { get; set; } = new HashSet<UserProfile>();
    public virtual ICollection<InternalUserProfile> InternalProfileForJobs { get; set; } =
        new HashSet<InternalUserProfile>();
    public virtual ICollection<InternalUserProfile> InternalProfileForDepartments { get; set; } =
        new HashSet<InternalUserProfile>();
}
