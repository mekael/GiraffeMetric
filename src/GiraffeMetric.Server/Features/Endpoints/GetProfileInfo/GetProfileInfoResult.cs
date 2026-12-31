

using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetProfileInfo;

public class GetProfileInfoResult
{
    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }


    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }


    [JsonPropertyName("playerXP")]
    public long PlayerXP { get; set; }


    [JsonPropertyName("skill")]
    public long Skill { get; set; }


    [JsonPropertyName("gameCredits")]
    public long GameCredits { get; set; }


    [JsonPropertyName("portraitSelection")]
    public long PortraitSelection { get; set; }


 

}