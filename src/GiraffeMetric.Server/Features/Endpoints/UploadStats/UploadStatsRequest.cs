


using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.UploadStats;
public class UploadStatsRequest
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }
 
    [JsonPropertyName("nonce")]
    public long nonce { get; set; }
}