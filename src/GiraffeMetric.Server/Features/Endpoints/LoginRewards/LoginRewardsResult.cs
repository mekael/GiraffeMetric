using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.LoginRewards;

public class LoginRewardsResult
{

    // no clue why this f*cking works
    [JsonPropertyName("success")]
    public bool success {get;set;} = true;
}

 