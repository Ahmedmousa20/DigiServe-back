namespace core.Dtos;

public class PageFeedbackSummaryDto
{
    public int PageId { get; set; }
    public string? PageName { get; set; }
    public string? PageNameAr { get; set; }
    public int HelpfulCount { get; set; }
    public int NonHelpfulCount { get; set; }
    public List<ReasonCountDto> TopHelpfulReasons { get; set; } = new();
    public List<ReasonCountDto> TopNonHelpfulReasons { get; set; } = new();
}
