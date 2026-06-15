using CryptidRegistry.Application.Sightings;
using CryptidRegistry.Application.Sightings.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CryptidRegistry.Api.Endpoints;

public static class SightingEndpoints
{
    public static RouteGroupBuilder MapSightingEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", GetSightingById);
        return group;
    }

    public static RouteGroupBuilder MapCryptidSightingEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetSightingsByCryptid);
        group.MapPost("/", ReportSighting);
        return group;
    }

    private static async Task<Results<Created<SightingResponse>, NotFound>> ReportSighting(Guid cryptidId, CreateSightingRequest request, [FromHeader(Name = "X-Investigator-Id")] Guid investigatorId, SightingService service, CancellationToken cancellationToken)
    {
        var sighting = await service.CreateAsync(cryptidId, request, investigatorId, cancellationToken);
        return sighting is null
            ? TypedResults.NotFound()
            : TypedResults.Created($"/v1/sightings/{sighting.Id}", sighting);
    }

    private static async Task<Results<Ok<SightingResponse>, NotFound>> GetSightingById(Guid id, SightingService service, CancellationToken cancellationToken)
    {
        var sighting = await service.GetByIdAsync(id, cancellationToken);
        return sighting is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(sighting);
    }

    private static async Task<Results<Ok<IReadOnlyList<SightingResponse>>, NotFound>> GetSightingsByCryptid(Guid cryptidId, SightingService service, CancellationToken cancellationToken)
    {
        var sightings = await service.GetByCryptidAsync(cryptidId, cancellationToken);
        return sightings is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(sightings);
    }
}
