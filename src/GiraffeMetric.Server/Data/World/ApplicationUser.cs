using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GiraffeMetric.Server.Data.World;

public class ApplicationUser : IdentityUser<Guid>
{

    public string Mongoid { get; set; }
    public int TotalNumberOfDaysLoginCount { get; set; }
    public int LoginStreak { get; set; }
    public DateTimeOffset LastLoginTimestamp { get; set; }
    public List<LoginTrackingItem> LoginTrackingItems {get;set;}
    
    [InverseProperty("OwningUser")]
    public List<Friend> Friends { get; set; }

    public List<Deck> Decks {get;set;} 
    public List<InventoryItem> InventoryItem {get;set;} 
}