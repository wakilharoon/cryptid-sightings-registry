using CryptidRegistry.Domain.Cryptids;
using CryptidRegistry.Domain.Sightings;
using Microsoft.EntityFrameworkCore;

namespace CryptidRegistry.Infrastructure.Persistence;

public class CryptidDbContext(DbContextOptions<CryptidDbContext> options) : DbContext(options)
{
    public DbSet<Cryptid> Cryptids => Set<Cryptid>();
    public DbSet<Sighting> Sightings => Set<Sighting>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Sighting>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Property<Guid>("Version").CurrentValue = Guid.NewGuid();
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CryptidDbContext).Assembly);
    }
}
