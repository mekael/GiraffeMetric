using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.Login;

public class AELoginResult
{


    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("Nonce")]
    public long nonce { get; set; }


    [JsonPropertyName("DisplayName")]
    public string DisplayName { get; set; }

    [JsonPropertyName("BuildLabel")]
    public string BuildLabel { get; set; }

    [JsonPropertyName("NRS")]
    public AELoginResultNRS NRS { get; set; } = new();

    [JsonPropertyName("IRC")]
    public AELoginResultIRC IRC { get; set; } = new();

    [JsonPropertyName("SteamId")]
    public string SteamId { get; set; }

    [JsonPropertyName("SteamEconomyId")]
    public string SteamEconomyId { get; set; }

    [JsonPropertyName("CountryCode")]
    public string CountryCode { get; set; }

    [JsonPropertyName("nonSteamPartner")]
    public string nonSteamPartner { get; set; }

    [JsonPropertyName("IsMinor")]
    public bool IsMinor { get; set; }

    [JsonPropertyName("LogMe")]
    public bool LogMe { get; set; }

    [JsonPropertyName("TwitchAuthToken")]
    public string TwitchAuthToken { get; set; }
}

public class AELoginResultNRS
{
    
}

public class AELoginResultIRC
{
    
}