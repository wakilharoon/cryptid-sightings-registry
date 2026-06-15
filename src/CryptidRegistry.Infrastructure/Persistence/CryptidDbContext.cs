using CryptidRegistry.Domain.Cryptids;
using CryptidRegistry.Domain.Sightings;
using Microsoft.EntityFrameworkCore;

namespace CryptidRegistry.Infrastructure.Persistence;

public class CryptidDbContext(DbContextOptions<CryptidDbContext> options) : DbContext(options)
{
    public DbSet<Cryptid> Cryptids => Set<Cryptid>();
    public DbSet<Sighting> Sightings => Set<Sighting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CryptidDbContext).Assembly);
    }
}
