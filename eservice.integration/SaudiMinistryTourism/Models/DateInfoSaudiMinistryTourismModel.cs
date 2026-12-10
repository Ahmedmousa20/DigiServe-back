using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public sealed class DateInfoSaudiMinistryTourismModel
{
    [JsonPropertyName("gregorianDate")]
    public string? GregorianDate { get; set; }

    [JsonPropertyName("hijriDate")]
    public string? HijriDate { get; set; }
}
