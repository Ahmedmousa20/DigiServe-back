using Newtonsoft.Json;

namespace Core.SharedModels.Response;

public class ApiResponse<T>
{
    [JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
    public T? Data { get; set; }

    [JsonProperty("error")]
    public ErrorInfo? Error { get; set; }

    public static ApiResponse<T> Success(T data) => new ApiResponse<T> { Data = data };

    public static ApiResponse<T> Fail(
        string messageKey,
        string? defaultMessage = null,
        Dictionary<string, string[]>? details = null
    ) =>
        new ApiResponse<T>
        {
            Error = new ErrorInfo
            {
                MessageKey = messageKey,
                Message = defaultMessage ?? messageKey,
                Details = details,
            },
        };
}
