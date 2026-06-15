using System.ComponentModel.DataAnnotations;

namespace CryptidRegistry.Application.Sightings.DTOs;

public sealed record CreateSightingRequest(
    [property: Range(-90, 90)]
    double Latitude,

    [property: Range(-180, 180)]
    double Longitude,

    [property: Required]
    [property: StringLength(2000, MinimumLength = 1)]
    string Description,

    DateTimeOffset ObservedAt);
