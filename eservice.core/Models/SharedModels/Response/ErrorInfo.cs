using Newtonsoft.Json;

namespace Core.SharedModels.Response;

public class ErrorInfo
{
    /// <summary>
    /// An i18n key that the front end can use to look up a localized string.
    /// </summary>
    [JsonProperty("messageKey")]
    public string MessageKey { get; set; } = string.Empty;

    /// <summary>
    /// An integer code identifying the type of error (e.g. 1001 = InvalidCredentials).
    /// </summary>
    // [JsonProperty("code")]
    // public int Code { get; set; }

    /// <summary>
    /// (Optional) A default/fallback English message, primarily for debugging.
    /// The front end can ignore this or display it if translation is missing.
    /// </summary>
    [JsonProperty("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// (Optional) Additional details, e.g. validation‐specific fields or parameter names.
    /// </summary>
    [JsonProperty("details", NullValueHandling = NullValueHandling.Ignore)]
    public IDictionary<string, string[]>? Details { get; set; } = new Dictionary<string, string[]>();
}
