using System.Text.Json.Serialization;
using GiraffeMetric.Server.Features.Shared;

namespace GiraffeMetric.Server.Features.Endpoints.GetDecks;

public class GetDecksResult
{

    // no clue why this f*cking works
    [JsonPropertyName("success")]
    public bool success { get; set; } = true;

    [JsonPropertyName("decks")]
    public List<GetDecksResultDeck> decks { get; set; } = new List<GetDecksResultDeck>(){new GetDecksResultDeck()};

}



public class GetDecksResultDeck
{

    [JsonPropertyName("deckId")]
    public MongoId deckId { get; set; }
    [JsonPropertyName("deckName")]
    public string deckName { get; set; }
    [JsonPropertyName("deckType")]
    public string deckType { get; set; }  //DECK_STARTER, DECK_PROGRESSION, DECK_AI

    [JsonPropertyName("character")]
    public string character { get; set; }
    [JsonPropertyName("cards")]
    public List<string> cards { get; set; }

    [JsonPropertyName("demoCards")]
    public List<string> demoCards { get; set; }

    [JsonPropertyName("locked")]
    public int locked { get; set; } =0;
}



/*
deck.deckId�����deck.deckName ���deck.deckType ���deck.character ��deck.cards ������deck.demoCards ��deck.locked

*/