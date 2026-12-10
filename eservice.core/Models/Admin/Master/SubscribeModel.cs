namespace Core.Models.Admin.Master;

public class SubscribeModel
{
    public int Id { get; set; }

    public string? Email { get; set; }
    public bool? IsActive { get; set; }

    public DateTime? CreationDate { get; set; } = DateTime.Now;
    public byte[] ConcurrencyUpdateVersion { get; set; } = null!;
}
