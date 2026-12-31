
using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Data.Game;

public class NewsItem {
        [JsonPropertyName("title")]
        public string Title {get;set;}

        [JsonPropertyName("content")]
        public string Content {get;set;}

        [JsonPropertyName("image")]
        public string Image {get;set;}

        [JsonPropertyName("video")]
        public string Video {get;set;}
}