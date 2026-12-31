

using System.Text.Json.Serialization;
using GiraffeMetric.Server.Data.Game;

namespace GiraffeMetric.Server.Features.Endpoints.GetPurchasable;

public class GetPurchasableResult
{

    [JsonPropertyName("success")]
    public bool success { get; set; }

    [JsonPropertyName("output")]
    public List<PurchaseableItemDefinition> output { get; set; } = new List<PurchaseableItemDefinition>();

}

public class GetPurchasableResultItem
{
    [JsonPropertyName("Name")]
    public string Name { get; set; }

    [JsonPropertyName("TypeId")]
    public string TypeId { get; set; }

    [JsonPropertyName("ConcreteType")]
    public string ConcreteType { get; set; }  

    [JsonPropertyName("Resource")]
    public string Resource { get; set; }

    [JsonPropertyName("GameCredits")]
    public long GameCredits { get; set; }

    [JsonPropertyName("DiscountGameCredits")]
    public long DiscountGameCredits { get; set; }
}