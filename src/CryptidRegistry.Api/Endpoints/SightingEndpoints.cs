using CryptidRegistry.Api.Infrastructure;
using CryptidRegistry.Application.Common;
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
        group.MapPut("/{id:guid}/verification", UpdateVerification);
        return group;
    }

    public static RouteGroupBuilder MapCryptidSightingEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetSightingsByCryptid);
        group.MapPost("/", ReportSighting);
        return group;
    }

    private static async Task<Results<Created<SightingResponse>, NotFound, ProblemHttpResult>> ReportSighting(Guid cryptidId, CreateSightingRequest request, [FromHeader(Name = "X-Investigator-Id")] Guid? investigatorId, SightingService service, CancellationToken cancellationToken)
    {
        if (investigatorId is null || investigatorId == Guid.Empty)
        {
            return TypedResults.Problem(
                title: "Missing investigator identity",
                detail: "The 'X-Investigator-Id' header is required and must be a non-empty GUID.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var sighting = await service.CreateAsync(cryptidId, request, investigatorId.Value, cancellationToken);
        return sighting is null
            ? TypedResults.NotFound()
            : TypedResults.Created($"/v1/sightings/{sighting.Id}", sighting);
    }

    private static async Task<Results<Ok<SightingResponse>, NotFound>> GetSightingById(Guid id, SightingService service, HttpContext httpContext, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        if (result is null)
            return TypedResults.NotFound();

        var (response, version) = result.Value;

        if (version is not null)
            httpContext.Response.Headers.ETag = ETag.FromVersion(version.Value);

        return TypedResults.Ok(response);
    }

    private static async Task<Results<Ok<PagedResult<SightingResponse>>, NotFound>> GetSightingsByCryptid(Guid cryptidId, [AsParameters] PaginationParameters pagination, SightingService service, CancellationToken cancellationToken)
    {
        var sightings = await service.GetByCryptidPagedAsync(cryptidId, pagination, cancellationToken);
        return sightings is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(sightings);
    }

    private static async Task<Results<Ok<SightingResponse>, NotFound, ProblemHttpResult>> UpdateVerification(Guid id, UpdateVerificationRequest request, [FromHeader(Name = "If-Match")] string? ifMatch, SightingService service, HttpContext httpContext, CancellationToken cancellationToken)
    {
        var expectedVersion = ETag.ParseVersion(ifMatch);
        if (expectedVersion is null)
        {
            return TypedResults.Problem(
                title: "Precondition required",
                detail: "This update requires an 'If-Match' header containing the current ETag of the sighting.",
                statusCode: StatusCodes.Status428PreconditionRequired);
        }

        var sighting = await service.UpdateVerificationAsync(id, request.Status, expectedVersion.Value, cancellationToken);

        return sighting is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(sighting);
    }
}
