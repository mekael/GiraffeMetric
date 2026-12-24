using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetItems;

public class GetItemsResult
{

    // no clue why this f*cking works
    [JsonPropertyName("success")]
    public bool success {get;set;} = true;
}

 