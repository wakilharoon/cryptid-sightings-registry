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
        if (!await cryptidRepository.ExistsAsync(cryptidId, cancellationToken))
            return null;

        var location = new Coordinates(request.Latitude, request.Longitude);
        var sighting = new Sighting(cryptidId, location, request.Description, request.ObservedAt, reportedBy);

        await sightingRepository.AddAsync(sighting, cancellationToken);
        await sightingRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(sighting);
    }

    public async Task<(SightingResponse Response, Guid? Version)?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sighting = await sightingRepository.GetByIdAsync(id, cancellationToken);
        if (sighting is null)
            return null;

        var version = sightingRepository.GetVersion(sighting);
        return (MapToResponse(sighting), version);
    }

    public async Task<IReadOnlyList<SightingResponse>?> GetByCryptidAsync(Guid cryptidId, CancellationToken cancellationToken = default)
    {
        if (!await cryptidRepository.ExistsAsync(cryptidId, cancellationToken))
            return null;

        var sightings = await sightingRepository.GetByCryptidAsync(cryptidId, cancellationToken);
        return sightings.Select(MapToResponse).ToList();
    }

    public async Task<SightingResponse?> UpdateVerificationAsync(Guid id, VerificationStatus targetStatus, CancellationToken cancellationToken = default)
    {
        var sighting = await sightingRepository.GetByIdAsync(id, cancellationToken);
        
        if (sighting is null)
            return null;

        switch (targetStatus)
        {
            case VerificationStatus.UnderReview:
                sighting.StartReview();
                break;
            case VerificationStatus.Verified:
                sighting.Verify();
                break;
            case VerificationStatus.Debunked:
                sighting.Debunk();
                break;
            case VerificationStatus.Submitted:
                throw new ArgumentException("Cannot transition a sighting back to Submitted.");
            default:
                throw new ArgumentException($"Unknown target status '{targetStatus}'.");
        }

        await sightingRepository.SaveChangesAsync(cancellationToken);
        return MapToResponse(sighting);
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
