using CryptidRegistry.Application.Cryptids.DTOs;
using CryptidRegistry.Application.Cryptids.Interfaces;
using CryptidRegistry.Domain.Cryptids;

namespace CryptidRegistry.Application.Cryptids;

public sealed class CryptidService(ICryptidRepository repository)
{
    public async Task<IReadOnlyList<CryptidResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cryptids = await repository.GetAllAsync(cancellationToken);
        return [.. cryptids.Select(MapToResponse)];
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
