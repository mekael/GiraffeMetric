
using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Data.Game;

public class GameItemDefinition {

        [JsonPropertyName("resource")]
        public string Resource {get;set;}

        [JsonPropertyName("concreteType")]
        public string ConcreteType {get;set;}

        [JsonPropertyName("category")]
        public string Category {get;set;}

        [JsonPropertyName("name")]
        public string Name {get;set;}

        [JsonPropertyName("rarity")]
        public string Rarity {get;set;}
}
