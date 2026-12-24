using System.Text.Json.Serialization;

namespace GiraffeMetric.Server.Features.Shared;

    public class MongoId
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        public MongoId(string id)
        {
            this.Id = id;
        }
    }
