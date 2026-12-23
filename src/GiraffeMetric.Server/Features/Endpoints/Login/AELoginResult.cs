namespace GiraffeMetric.Server.Features.Endpoints.Login;
public class AELoginResult
{
    public string Id {get;set;}
    public long nonce {get;set;}
    public string DisplayName {get;set;}
    public string BuildLabel {get;set;}
    public string NRS {get;set;}
    public string IRC {get;set;}
    public string SteamId {get;set;}
    public string SteamEconomyId {get;set;}
    public string CountryCode {get;set;}
    public string nonSteamPartner {get;set;}
    public string IsMinor {get;set;}
    public string LogMe {get;set;}
    public string TwitchAuthToken {get;set;}
}