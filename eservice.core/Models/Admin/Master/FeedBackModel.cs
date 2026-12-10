namespace Core.Models.Admin.Master;

public class FeedBackModel : IModelMarker
{
    public int Id { get; set; }

    public int? FkFeedBackId { get; set; }

    public bool? IsChecked { get; set; }

    public DateTime? CreationDate { get; set; } = DateTime.Now;
    public byte[]? ConcurrencyUpdateVersion { get; set; }
}
