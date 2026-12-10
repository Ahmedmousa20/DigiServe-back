namespace Core.FilterParamsModels.Master;

public class FeedBackResultFilterParams : BaseFilterParams
{
    public int? PageId { get; set; }

    public bool? IsHelpful { get; set; }

    public string? Reason { get; set; }

    public DateTime? CreationDate { get; set; }
    public DateTime? FeedbackDateFrom { get; set; }
    public DateTime? FeedbackDateTo { get; set; }

    public override string Schema => "Master";
}
