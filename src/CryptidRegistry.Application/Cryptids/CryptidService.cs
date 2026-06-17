using CryptidRegistry.Application.Common;
using CryptidRegistry.Application.Cryptids.DTOs;
using CryptidRegistry.Application.Cryptids.Interfaces;
using CryptidRegistry.Domain.Cryptids;

namespace CryptidRegistry.Application.Cryptids;

public sealed class CryptidService(ICryptidRepository repository)
{
    public async Task<PagedResult<CryptidResponse>> GetPagedAsync(PaginationParameters pagination, CancellationToken cancellationToken = default)
    {
        var (page, pageSize) = pagination.Normalized();

        var (cryptids, totalCount) = await repository.GetPagedAsync(page, pageSize, cancellationToken);

        var items = cryptids.Select(MapToResponse).ToList();

        return new PagedResult<CryptidResponse>(items, page, pageSize, totalCount);
    }

    public async Task<CryptidResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cryptid = await repository.GetByIdAsync(id, cancellationToken);
        return cryptid is null ? null : MapToResponse(cryptid);
    }

    public async Task<CryptidResponse> CreateAsync(CreateCryptidRequest request, CancellationToken cancellationToken = default)
    {
        var cryptid = new Cryptid(request.Name, request.Description, request.Habitat);

        await repository.AddAsync(cryptid, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(cryptid);
    }

    private static CryptidResponse MapToResponse(Cryptid cryptid) =>
        new(cryptid.Id, cryptid.Name, cryptid.Description, cryptid.Habitat);
}
