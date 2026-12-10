using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class TransactionEntityBaseWithoutReleations : IModelMarker
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Key]
    public int Id { get; set; }
    public DateTime CreationDate { get; set; }
    public int? CreationUserId { get; set; }
    public DateTime? LastUpdateDate { get; set; }
    public int? LastUpdateUserId { get; set; }
    //public byte[]? ConcurrencyUpdateVersion { get; set; }
}
