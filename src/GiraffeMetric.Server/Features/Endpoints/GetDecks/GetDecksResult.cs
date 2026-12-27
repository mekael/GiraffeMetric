using System.Text.Json.Serialization;
using GiraffeMetric.Server.Features.Shared;

namespace GiraffeMetric.Server.Features.Endpoints.GetDecks;

public class GetDecksResult : SharedEndpointResultEntity
{
    [JsonPropertyName("decks")]
    public IEnumerable<GetDecksResultDeck> decks { get; set; } = new List<GetDecksResultDeck>(){new GetDecksResultDeck()};
}



public class GetDecksResultDeck
{

    [JsonPropertyName("deckId")]
    public string deckId { get; set; }
    [JsonPropertyName("deckName")]
    public string deckName { get; set; }
    [JsonPropertyName("deckType")]
    public string deckType { get; set; }  // DECK_USER_CREATED, DECK_STARTER, DECK_PROGRESSION, DECK_PURCHASE, DECK_AI

    [JsonPropertyName("character")]
    public string character { get; set; }
    [JsonPropertyName("cards")]
    public List<string> cards { get; set; }

    [JsonPropertyName("demoCards")]
    public List<string> demoCards { get; set; }

    [JsonPropertyName("locked")]
    public bool locked { get; set; } 
}