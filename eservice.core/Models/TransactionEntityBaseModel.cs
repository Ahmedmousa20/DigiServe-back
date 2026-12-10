namespace Core.Models;

public class TransactionEntityBaseModel : IModelMarker
{
    public int? Id { get; set; }
    public DateTime CreationDate { get; set; }
    public int? CreationUserId { get; set; }
    public DateTime? LastUpdateDate { get; set; }
    public int? LastUpdateUserId { get; set; }
    //public byte[] ConcurrencyUpdateVersion { get; set; } = null!;
}
