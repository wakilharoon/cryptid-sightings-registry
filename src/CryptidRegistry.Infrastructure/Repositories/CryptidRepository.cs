using CryptidRegistry.Application.Cryptids.Interfaces;
using CryptidRegistry.Domain.Cryptids;
using CryptidRegistry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CryptidRegistry.Infrastructure.Repositories;

public class CryptidRepository(CryptidDbContext context) : ICryptidRepository
{
    public async Task AddAsync(Cryptid cryptid, CancellationToken cancellationToken = default)
    {
        await context.Cryptids.AddAsync(cryptid, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Cryptids
            .AnyAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Cryptid> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = context.Cryptids
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Cryptid?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Cryptids
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
