using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace GiraffeMetric.Server.Data.World;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public override int SaveChanges()
    {
        var addedOrUpdatedEntries = ChangeTracker.Entries<EntityBase>().Where(w => w.State == EntityState.Added || w.State == EntityState.Modified);
        var addedEntries = ChangeTracker.Entries<EntityBase>().Where(w => w.State == EntityState.Added);
        foreach (var entry in addedOrUpdatedEntries)
        {
            entry.Entity.LastModificationTimestamp = DateTimeOffset.Now;
        }

        foreach (var entry in addedEntries)
        {
            entry.Entity.CreationTimestamp = DateTimeOffset.Now;
        }

        return base.SaveChanges();
    }

    public DbSet<LoginTrackingItem> LoginTrackingItems { get; set; }
    public DbSet<Friend> Friends { get; set; }
    public DbSet<Deck> Decks { get; set; }
    public DbSet<DeckInventoryItemRelationship> DeckInventoryItemRelationships { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }



}