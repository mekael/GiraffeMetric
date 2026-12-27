using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Endpoints.GetItems;

public class GetItemsResult
{

    // no clue why this f*cking works
    [JsonPropertyName("success")]
    public bool success { get; set; } = true;

    [JsonPropertyName("gameCredits")]
    public long GameCredits { get; set; }


    [JsonPropertyName("items")]
    public List<GetItemsResultItem> items { get; set; } = new List<GetItemsResultItem>();
}


public class GetItemsResultItem
{

    [JsonPropertyName("assetId")]
    public string AssetId { get; set; }
    [JsonPropertyName("resource")]
    public string Resource { get; set; }

    [JsonPropertyName("quality")]
    public int Quality { get; set; }

    [JsonPropertyName("variant")]
    public int Variant { get; set; }

    [JsonPropertyName("typeId")]
    public string TypeId { get; set; }
    [JsonPropertyName("concreteType")]
    public string ConcreteType { get; set; }
    /*
    item.assetId����item.resource���item.quality����item.variant����item.typeId�����item.concreteType
    
    */


}

