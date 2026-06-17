using CryptidRegistry.Domain.Cryptids;

namespace CryptidRegistry.Application.Cryptids.Interfaces;

public interface ICryptidRepository
{
    Task<Cryptid?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Cryptid> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Cryptid cryptid, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
