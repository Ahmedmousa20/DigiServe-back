using System.Text.Json;
using Newtonsoft.Json;

namespace eservice.integration.SaudiMinistryCommerce.Models;

public class YefiResponseHeaderSaudiMinistryCommerceModel
{
    [JsonProperty("YeFI-Source-Id")]
    public string YeFISourceId { get; set; }

    [JsonProperty("YeFI-Time-Stamp")]
    public DateTime YeFITimeStamp { get; set; }

    [JsonProperty("YeFI-Message-Id")]
    public string YeFIMessageId { get; set; }
}
