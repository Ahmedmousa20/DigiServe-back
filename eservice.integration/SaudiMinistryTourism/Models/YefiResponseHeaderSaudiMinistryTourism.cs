using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public class YefiResponseHeaderSaudiMinistryTourism
{
    [JsonPropertyName("YeFI-Source-Id")]
    public string? SourceId { get; set; }

    [JsonPropertyName("YeFI-Time-Stamp")]
    public string? TimeStamp { get; set; }

    [JsonPropertyName("YeFI-Message-Id")]
    public string? MessageId { get; set; }
}
