using CryptidRegistry.Application.Cryptids;
using CryptidRegistry.Application.Cryptids.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CryptidRegistry.Api.Endpoints;

public static class CryptidEndpoints
{
    public static RouteGroupBuilder MapCryptidEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetAllCryptids);
        group.MapGet("/{id:guid}", GetCryptidById);
        group.MapPost("/", CreateCryptid);
        return group;
    }

    private static async Task<Ok<IReadOnlyList<CryptidResponse>>> GetAllCryptids(CryptidService service, CancellationToken cancellationToken)
    {
        var cryptids = await service.GetAllAsync(cancellationToken);
        return TypedResults.Ok(cryptids);
    }

    private static async Task<Results<Ok<CryptidResponse>, NotFound>> GetCryptidById(Guid id, CryptidService service, CancellationToken cancellationToken)
    {
        var cryptid = await service.GetByIdAsync(id, cancellationToken);
        return cryptid is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(cryptid);
    }

    private static async Task<Created<CryptidResponse>> CreateCryptid(CreateCryptidRequest request, CryptidService service, CancellationToken cancellationToken)
    {
        var cryptid = await service.CreateAsync(request, cancellationToken);
        return TypedResults.Created($"/v1/cryptids/{cryptid.Id}", cryptid);
    }
}