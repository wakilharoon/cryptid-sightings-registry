using CryptidRegistry.Domain.Cryptids;
using CryptidRegistry.Domain.Sightings;
using Microsoft.EntityFrameworkCore;

namespace CryptidRegistry.Infrastructure.Persistence;

public class CryptidDbContext : DbContext
{
    public CryptidDbContext(DbContextOptions<CryptidDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cryptid> Cryptids => Set<Cryptid>();
    public DbSet<Sighting> Sightings => Set<Sighting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CryptidDbContext).Assembly);
    }
}
