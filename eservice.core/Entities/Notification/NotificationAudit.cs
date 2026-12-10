using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts;
using core.Entities.Master;
using Core.Entities.Admin.Lookup;
using Core.Entities.Auth;

namespace core.Entities.Notification;

[Table("NotificationAudit", Schema = "Audit")]

public class NotificationAudit
{
    public NotificationAudit()
    {
        CreationDate = DateTime.UtcNow;
    }
    public int Id { get; set; }
    public int? FKUserProfileId { get; set; }
    public int? FKLinkedAccountId { get; set; }
    [StringLength(250)]
    public string RequestNumber { get; set; }
    public int FKStatusId { get; set; }
    public int FKServiceId { get; set; }
    [StringLength(250)]
    public string ServiceAr { get; set; }
    [StringLength(250)]
    public string ServiceEn { get; set; }
    [StringLength(250)]
    public string StatusAr { get; set; }
    [StringLength(250)]
    public string StatusEn { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreationDate { get; set; }

    [ForeignKey(nameof(FKStatusId))]
    public Status Status { get; set; }

    [ForeignKey(nameof(FKServiceId))]
    public Service Service { get; set; }

    [ForeignKey(nameof(FKUserProfileId))]
    public UserProfile UserProfile { get; set; }
    [ForeignKey(nameof(FKLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }

}
