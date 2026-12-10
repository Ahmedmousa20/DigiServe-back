using Newtonsoft.Json;

namespace Core.SharedModels.Response;

public class PaginatedResult<T>
{
    [JsonProperty("list", NullValueHandling = NullValueHandling.Ignore)]
    public List<T>? List { get; set; }

    [JsonProperty("paginationInfo", NullValueHandling = NullValueHandling.Ignore)]
    public PagingInfo? PaginationInfo { get; set; }
}
