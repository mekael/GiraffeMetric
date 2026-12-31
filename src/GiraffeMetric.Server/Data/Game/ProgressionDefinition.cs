
using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Data.Game;

public class ProgressionDefinition {
        [JsonPropertyName("board")]
        public int Board {get;set;}

        [JsonPropertyName("id")]
        public int Id {get;set;}

        [JsonPropertyName("xp")]
        public int XP {get;set;}

        [JsonPropertyName("sku")]
        public string SKU {get;set;}
}