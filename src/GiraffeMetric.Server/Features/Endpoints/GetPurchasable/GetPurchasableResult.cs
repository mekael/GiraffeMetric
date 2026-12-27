

using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetPurchasable;

public class GetPurchasableResult
{

    [JsonPropertyName("success")]
    public bool success { get; set; }

    [JsonPropertyName("output")]
    public List<GetPurchasableResultItem> output { get; set; } = new List<GetPurchasableResultItem>();

}

public class GetPurchasableResultItem
{
    [JsonPropertyName("Name")]
    public string Name { get; set; }

    [JsonPropertyName("TypeId")]
    public string TypeId { get; set; }

    [JsonPropertyName("ConcreteType")]
    public string ConcreteType { get; set; } // the parent of the resource. 

    [JsonPropertyName("Resource")]
    public string Resource { get; set; }

    [JsonPropertyName("GameCredits")]
    public long GameCredits { get; set; }

    [JsonPropertyName("DiscountGameCredits")]
    public long DiscountGameCredits { get; set; }
}