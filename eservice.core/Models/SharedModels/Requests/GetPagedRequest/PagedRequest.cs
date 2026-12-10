namespace core.Models.SharedModels.Requests.PagedRequest;

public class PagedRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public GlobalSearchSpec? GlobalSearch { get; set; }
    public List<FilterRule>? Filters { get; set; } = new();
    public List<RangeFilterRule>? RangeFilters { get; set; } = new();
    public SortSpec? Sort { get; set; }
    public List<IncludeSpec>? Includes { get; set; } = new();
    public SelectSpec Select { get; set; }
    //public List<ExpandedIncludeSpec>? ExpandedIncludes { get; set; } = new();
}





