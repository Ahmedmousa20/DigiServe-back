using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Auth;
using eservice_core.Entities;

namespace core.Entities.ReplyMessage;

[Table(nameof(ReplyMessage), Schema = nameof(services))]
public sealed class ReplyMessage : BaseEntity, IEntityMarker
{
    [StringLength(50)]
    public string RequestNumber { get; set; }

    // No length limit: licensing notes (e.g. the standard conditions text) can exceed 1000 characters.
    public string InternalMessage { get; set; }

    public string ExternalMessage { get; set; }

    public DateTime CreationDate { get; set; }
    public int CreationUserId { get; set; }

    [ForeignKey("CreationUserId")]
    public UserProfile? CreationUser { get; set; }
}
