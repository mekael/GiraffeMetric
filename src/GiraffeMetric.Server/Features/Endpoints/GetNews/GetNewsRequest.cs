using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetNews;

public class GetNewsRequest
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }
 
    [JsonPropertyName("nonce")]
    public long nonce { get; set; }
}