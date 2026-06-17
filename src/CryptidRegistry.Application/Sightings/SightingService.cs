using CryptidRegistry.Application.Common;
using CryptidRegistry.Application.Cryptids.DTOs;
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

    public async Task<PagedResult<SightingResponse>?> GetByCryptidPagedAsync(Guid cryptidId, PaginationParameters pagination, CancellationToken cancellationToken = default)
    {
        if (!await cryptidRepository.ExistsAsync(cryptidId, cancellationToken))
            return null;

        var (page, pageSize) = pagination.Normalized();

        var (sightings, totalCount) = await sightingRepository.GetByCryptidPagedAsync(cryptidId, page, pageSize, cancellationToken);

        var items = sightings.Select(MapToResponse).ToList();

        return new PagedResult<SightingResponse>(items, page, pageSize, totalCount);
    }

    public async Task<SightingResponse?> UpdateVerificationAsync(Guid id, VerificationStatus targetStatus, Guid expectedVersion, CancellationToken cancellationToken = default)
    {
        var sighting = await sightingRepository.GetByIdAsync(id, cancellationToken);
        
        if (sighting is null)
            return null;

        // Tell EF the version the client expects. If the row has changed since,
        // SaveChanges will throw DbUpdateConcurrencyException, mapped to 412.
        sightingRepository.SetOriginalVersion(sighting, expectedVersion);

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
