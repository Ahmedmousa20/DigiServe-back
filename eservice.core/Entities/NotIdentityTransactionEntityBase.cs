using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Auth;

namespace Core.Entities;

public class NotIdentityTransactionEntityBase : IEntityMarker
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Key]
    public int Id { get; set; }
    public DateTime CreationDate { get; set; }

    public int? CreationUserId { get; set; }
    public DateTime? LastUpdateDate { get; set; }
    public int? LastUpdateUserId { get; set; }

    [ForeignKey("CreationUserId")]
    public UserProfile? CreationUser { get; set; }

    [ForeignKey("LastUpdateUserId")]
    public UserProfile? LastUpdateUser { get; set; }

    //[Timestamp]
    //public byte[] ConcurrencyUpdateVersion { get; set; } = null!;
}
