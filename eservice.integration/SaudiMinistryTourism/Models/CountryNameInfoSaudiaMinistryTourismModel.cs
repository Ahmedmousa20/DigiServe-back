using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public sealed class CountryNameInfoSaudiaMinistryTourismModel
{
    [JsonPropertyName("countryNameArabic")]
    public string? CountryNameArabic { get; set; }

    [JsonPropertyName("countryNameEnglish")]
    public string? CountryNameEnglish { get; set; }
}
