using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Auth;

namespace core.Entities;

public abstract class InternalTransactionEntityBase
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Key]
    public int Id { get; set; }
    public DateTime CreationDate { get; set; }
    public int? CreationUserId { get; set; }
    public DateTime? LastUpdateDate { get; set; }
    public int? LastUpdateUserId { get; set; }

    [ForeignKey("CreationUserId")]
    public InternalUserProfile? CreationUser { get; set; }

    [ForeignKey("LastUpdateUserId")]
    public InternalUserProfile? LastUpdateUser { get; set; }
}
