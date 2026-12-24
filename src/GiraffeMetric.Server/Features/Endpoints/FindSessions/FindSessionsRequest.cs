using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.FindSessions;

public class FindSessionsRequest
{
    public string AccountId { get; set; }
    public long Nonce { get; set; }


    [JsonPropertyName("buildId")]
    public long BuildId { get; set; }

    [JsonPropertyName("manifestHashCRC")]
    public long manifestHashCRC { get; set; }

    [JsonPropertyName("gameModeId")]
    public long gameModeId { get; set; }

    [JsonPropertyName("freePublic")]
    public Dictionary<string, string> FreePublic { get; set; }

    [JsonPropertyName("regionId")]
    public long RegionId { get; set; }

    [JsonPropertyName("eloRating")]
    public int EloRating { get; set; }


    [JsonPropertyName("enforceElo")]
    public bool EnforceElo { get; set; }


    [JsonPropertyName("queryId")]
    public int QueryId { get; set; }
}



/*
{"buildId":1323695,"manifestHashCRC":3971697493,"gameModeId":8388608,"freePublic":{"$gte":1},"regionId":4,"eloRating":0,"enforceElo":true,"queryId":4}

*/