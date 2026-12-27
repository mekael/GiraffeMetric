
namespace GiraffeMetric.Server.Data.World;


public class DeckInventoryItemRelationship : EntityBase
{
    public Guid DeckId { get; set; }
    public Deck Deck { get; set; }
    public Guid InventoryItemId {get;set;}
    public InventoryItem InventoryItem {get;set;}
}