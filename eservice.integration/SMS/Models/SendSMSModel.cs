using System.Text.Json.Serialization;

namespace eservice.integration.SMS.Models;

public sealed class SendSMSModel
{
    [JsonPropertyName(nameof(MobileNumber))]
    public string MobileNumber { get; set; }

    [JsonPropertyName(nameof(MessageBody))]
    public string MessageBody { get; set; }
}
