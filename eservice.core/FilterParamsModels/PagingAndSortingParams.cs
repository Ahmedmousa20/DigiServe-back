using System.ComponentModel.DataAnnotations;

namespace Core.FilterParamsModels;

public class PagingAndSortingParams
{
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
    public int PageNumber { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Page size must be greater than 0")]
    public int PageSize { get; set; } = 10;
    public string? OrderBy { get; set; }
    public string? SortDir { get; set; }
}
