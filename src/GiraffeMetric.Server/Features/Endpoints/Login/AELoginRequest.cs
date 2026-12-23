


using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.Login;
public class AELoginRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; }
 
    [JsonPropertyName("password")]
    public string Password { get; set; }
 
    [JsonPropertyName("lang")]
    public string Language { get; set; }
 
    [JsonPropertyName("kick")]
    public bool Kick { get; set; }
 
    [JsonPropertyName("date")]
    public long Date { get; set; }
}