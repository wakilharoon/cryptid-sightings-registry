using CryptidRegistry.Application.Sightings.Interfaces;
using CryptidRegistry.Domain.Sightings;
using CryptidRegistry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CryptidRegistry.Infrastructure.Repositories;

public class SightingRepository(CryptidDbContext context) : ISightingRepository
{
    public async Task AddAsync(Sighting sighting, CancellationToken cancellationToken = default)
    {
        await context.Sightings.AddAsync(sighting, cancellationToken);
    }

    public async Task<(IReadOnlyList<Sighting> Items, int TotalCount)> GetByCryptidPagedAsync(Guid cryptidId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Sightings
            .Where(s => s.CryptidId == cryptidId)
            .OrderByDescending(s => s.ObservedAt)
            .ThenBy(s => s.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Sighting?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Sightings
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public void Remove(Sighting sighting)
    {
        context.Sightings.Remove(sighting);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }

    public Guid? GetVersion(Sighting sighting)
    {
        var entry = context.Entry(sighting);
        return entry.Property<Guid>("Version").CurrentValue;
    }

    public void SetOriginalVersion(Sighting sighting, Guid version)
    {
        context.Entry(sighting).Property<Guid>("Version").OriginalValue = version;
    }
}
