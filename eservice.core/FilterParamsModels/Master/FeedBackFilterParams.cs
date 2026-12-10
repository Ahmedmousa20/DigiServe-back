namespace Core.FilterParamsModels.Master;

public class FeedBackFilterParams : BaseFilterParams
{
    public int? FkFeedBackId { get; set; }

    public bool? IsChecked { get; set; }

    public DateTime? CreationDate { get; set; }

    public override string Schema => "Master";
}
