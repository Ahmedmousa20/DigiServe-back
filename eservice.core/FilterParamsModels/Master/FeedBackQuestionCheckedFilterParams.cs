namespace Core.FilterParamsModels.Master;

public class FeedBackQuestionCheckedFilterParams : BaseFilterParams
{
    public int? Id { get; set; }
    public int? FkFeedBackResultId { get; set; }

    public int? QuestionId { get; set; }

    public override string Schema => "Master";
}
