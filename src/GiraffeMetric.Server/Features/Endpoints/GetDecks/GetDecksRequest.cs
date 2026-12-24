


using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetDecks;
public class GetDecksRequest
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }
 
    [JsonPropertyName("nonce")]
    public long nonce { get; set; }
}