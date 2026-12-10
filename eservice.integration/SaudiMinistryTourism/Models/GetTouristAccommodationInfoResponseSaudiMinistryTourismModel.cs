using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public sealed class GetTouristAccommodationInfoResponseSaudiMinistryTourismModel
{
    [JsonPropertyName("yefiResponseHeader")]
    public YefiResponseHeaderSaudiMinistryTourism? Header { get; set; }

    [JsonPropertyName("TouristAccommodationInfo")]
    public List<TouristAccommodationInfoItemMinistryTourismModel>? TouristAccommodationInfo { get; set; }
}
