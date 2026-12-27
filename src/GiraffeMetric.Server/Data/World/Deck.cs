namespace GiraffeMetric.Server.Data.World;

public class Deck : EntityBase
{
    public Guid ApplicationUserId {get;set;}
    public ApplicationUser ApplicationUser {get;set;}

    public string ExternalDeckId { get; set; }
    public string DeckName { get; set; }
    public string CharacterId { get; set; }
    public string DeckType { get; set; }
    public bool IsLocked { get; set; }
    public List<DeckInventoryItemRelationship> Cards { get; set; }
}