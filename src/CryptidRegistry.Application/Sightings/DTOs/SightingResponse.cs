namespace CryptidRegistry.Application.Sightings.DTOs;

public sealed record SightingResponse(
    Guid Id,
    Guid CryptidId,
    double Latitude,
    double Longitude,
    string Description,
    DateTimeOffset ObservedAt,
    Guid ReportedBy,
    string Status,
    DateTimeOffset CreatedAt);
