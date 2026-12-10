using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public sealed class AddressInfoSaudiMinistryTourismModel
{
    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("streetName")]
    public string? StreetName { get; set; }

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("poBox")]
    public string? PoBox { get; set; }

    [JsonPropertyName("buildingNo")]
    public string? BuildingNo { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("district")]
    public string? District { get; set; }

    [JsonPropertyName("zipCode")]
    public string? ZipCode { get; set; }
}
