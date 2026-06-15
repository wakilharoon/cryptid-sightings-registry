using System.ComponentModel.DataAnnotations;

namespace CryptidRegistry.Application.Cryptids.DTOs;

public sealed record CreateCryptidRequest(
    [property: Required]
    [property: StringLength(200, MinimumLength = 1)]
    string Name,

    [property: Required]
    [property: StringLength(2000, MinimumLength = 1)]
    string Description,

    [property: StringLength(200)]
    string? Habitat);
