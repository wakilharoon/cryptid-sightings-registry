using CryptidRegistry.Application.Cryptids.Interfaces;
using CryptidRegistry.Application.Sightings.DTOs;
using CryptidRegistry.Application.Sightings.Interfaces;
using CryptidRegistry.Domain.Common;
using CryptidRegistry.Domain.Sightings;

namespace CryptidRegistry.Application.Sightings;

public sealed class SightingService(ISightingRepository sightingRepository, ICryptidRepository cryptidRepository)
{
    public async Task<SightingResponse?> CreateAsync(Guid cryptidId, CreateSightingRequest request, Guid reportedBy, CancellationToken cancellationToken = default)
    {
        // The parent cryptid must exist. Returning null signals "parent not found", 404.
        if (!await cryptidRepository.ExistsAsync(cryptidId, cancellationToken))
            return null;

        var location = new Coordinates(request.Latitude, request.Longitude);
        var sighting = new Sighting(cryptidId, location, request.Description, request.ObservedAt, reportedBy);

        await sightingRepository.AddAsync(sighting, cancellationToken);
        await sightingRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(sighting);
    }

    public async Task<SightingResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sighting = await sightingRepository.GetByIdAsync(id, cancellationToken);
        return sighting is null ? null : MapToResponse(sighting);
    }

    public async Task<IReadOnlyList<SightingResponse>?> GetByCryptidAsync(Guid cryptidId, CancellationToken cancellationToken = default)
    {
        if (!await cryptidRepository.ExistsAsync(cryptidId, cancellationToken))
            return null;

        var sightings = await sightingRepository.GetByCryptidAsync(cryptidId, cancellationToken);
        return sightings.Select(MapToResponse).ToList();
    }

    private static SightingResponse MapToResponse(Sighting sighting) =>
        new(
            sighting.Id,
            sighting.CryptidId,
            sighting.Location.Latitude,
            sighting.Location.Longitude,
            sighting.Description,
            sighting.ObservedAt,
            sighting.ReportedBy,
            sighting.Status.ToString(),
            sighting.CreatedAt);
}
