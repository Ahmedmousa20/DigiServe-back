using Newtonsoft.Json;

namespace Core.SharedModels.Response;

public class PagingInfo
{
    [JsonProperty("currentPage")]
    public int CurrentPage { get; set; }

    [JsonProperty("pageSize")]
    public int PageSize { get; set; }

    [JsonProperty("totalPages")]
    public int TotalPages => Convert.ToInt32(Math.Ceiling(TotalItems / Convert.ToDecimal(PageSize)));

    [JsonProperty("totalItems")]
    public int TotalItems { get; set; }
}
