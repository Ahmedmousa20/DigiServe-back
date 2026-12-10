using System.Text.Json.Serialization;

namespace eservice.integration.SaudiMinistryTourism.Models;

public sealed class GetTouristAccommodationInfoSaudiMinistryTourismModel
{
    [JsonPropertyName("GetTouristAccommodationInfoResponse")]
    public GetTouristAccommodationInfoResponseSaudiMinistryTourismModel? Response { get; set; }
}
