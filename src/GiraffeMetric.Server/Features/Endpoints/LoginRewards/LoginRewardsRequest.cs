


using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.LoginRewards;
public class LoginRewardsRequest
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }
 
    [JsonPropertyName("nonce")]
    public long nonce { get; set; }
}