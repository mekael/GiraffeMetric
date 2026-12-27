using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints;
public class SharedEndpointResultEntity
{
    [JsonPropertyName("success")]
    public bool success {get;set;}
}