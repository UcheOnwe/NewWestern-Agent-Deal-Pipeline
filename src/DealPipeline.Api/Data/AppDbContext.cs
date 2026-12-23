using DealPipeline.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace DealPipeline.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Deal> Deals => Set<Deal>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(32);
        builder.Properties<decimal>().HavePrecision(12, 2);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Deal>(deal =>
        {
            // Two moves from the same stage cannot both be saved.
            deal.Property(d => d.Stage).IsConcurrencyToken();
            deal.Ignore(d => d.IsOpen);
            deal.Ignore(d => d.Value);
            deal.HasIndex(d => d.PropertyId).IsUnique();
            deal.HasOne(d => d.Owner).WithMany().HasForeignKey(d => d.OwnerId).OnDelete(DeleteBehavior.Restrict);
        });
        model.Entity<Activity>()
            .HasOne<Agent>().WithMany().HasForeignKey(a => a.ActorId).OnDelete(DeleteBehavior.Restrict);
    }
}
