using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetPurchasable;

public class GetPurchasableRequest
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }
 
    [JsonPropertyName("nonce")]
    public long nonce { get; set; }
}