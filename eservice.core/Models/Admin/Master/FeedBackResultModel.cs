namespace Core.Models.Admin.Master;

public class FeedBackResultModel : IModelMarker
{
    public int Id { get; set; }

    public int? PageId { get; set; }

    public bool? IsHelpful { get; set; }

    public string? Reason { get; set; }

    public DateTime? CreationDate { get; set; } = DateTime.Now;

    public List<FeedBackQuestionCheckedModel> FeedBackQuestionChecked { get; set; }
}
