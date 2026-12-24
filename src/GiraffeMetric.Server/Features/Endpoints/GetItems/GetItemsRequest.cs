


using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetItems;
public class GetItemsRequest
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }
 
    [JsonPropertyName("nonce")]
    public long nonce { get; set; }
}