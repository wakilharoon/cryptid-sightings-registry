namespace CryptidRegistry.Application.Cryptids.DTOs;

public sealed record CryptidResponse(
    Guid Id,
    string Name,
    string Description,
    string? Habitat);
