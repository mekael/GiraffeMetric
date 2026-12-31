
using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Data.Game;

public class PurchaseableItemDefinition 
{
        [JsonPropertyName("Name")]
        public string Name {get;set;}

        [JsonPropertyName("TypeId")]
        public string TypeId {get;set;}

        [JsonPropertyName("ConcreteType")]
        public string ConcreteType {get;set;}

        [JsonPropertyName("Resource")]
        public string Resource {get;set;}

        [JsonPropertyName("GameCredits")]
        public int GameCredits {get;set;}

        [JsonPropertyName("DiscountGameCredits")]
        public int DiscountGameCredits {get;set;}
}