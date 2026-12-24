using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.HostSessions;

public class HostSessionsRequest
{
    public string AccountId {get;set;}
    public long Nonce {get;set;}
}