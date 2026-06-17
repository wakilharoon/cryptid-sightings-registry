using CryptidRegistry.Domain.Sightings;

namespace CryptidRegistry.Application.Sightings.Interfaces;

public interface ISightingRepository
{
    Task<Sighting?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Sighting> Items, int TotalCount)> GetByCryptidPagedAsync(Guid cryptidId, int page, int pageSize, CancellationToken cancellationToken = default);

    Task AddAsync(Sighting sighting, CancellationToken cancellationToken = default);

    void Remove(Sighting sighting);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Guid? GetVersion(Sighting sighting);

    void SetOriginalVersion(Sighting sighting, Guid version);
}
