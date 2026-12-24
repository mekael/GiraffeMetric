using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetProfileInfo;

public class GetProfileInfoRequest
{
    public string AccountId {get;set;}
    public long Nonce {get;set;}
}