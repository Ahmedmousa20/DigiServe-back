using System.Text.Json.Serialization;

namespace eservice.integration.SMS.Models;

public sealed class SendSMSResponseModel
{
    [JsonPropertyName(nameof(ArabicMessage))]
    public string ArabicMessage { get; set; }

    [JsonPropertyName(nameof(AttachmentNumber))]
    public string AttachmentNumber { get; set; }

    [JsonPropertyName(nameof(EnglishMessage))]
    public string EnglishMessage { get; set; }

    [JsonPropertyName(nameof(ErrorMessage))]
    public string ErrorMessage { get; set; }

    [JsonPropertyName(nameof(Id))]
    public string Id { get; set; }

    [JsonPropertyName(nameof(IsSuccessful))]
    public bool IsSuccessful { get; set; }
}
