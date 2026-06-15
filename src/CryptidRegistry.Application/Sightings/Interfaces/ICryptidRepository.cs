using CryptidRegistry.Domain.Cryptids;

namespace CryptidRegistry.Application.Sightings.Interfaces;

public interface ICryptidRepository
{
    Task<Cryptid?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Cryptid>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Cryptid cryptid, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
