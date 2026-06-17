using System.Net;
using System.Net.Http.Json;
using CryptidRegistry.Application.Cryptids.DTOs;
using CryptidRegistry.Application.Sightings.DTOs;

namespace CryptidRegistry.Tests.Integration;

public class SightingApiTests : IClassFixture<CryptidApiFactory>
{
    private readonly HttpClient _client;

    public SightingApiTests(CryptidApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<Guid> CreateCryptidAsync()
    {
        var response = await _client.PostAsJsonAsync(
            "/v1/cryptids",
            new { name = $"Cryptid-{Guid.NewGuid()}", description = "Test subject." });
        var cryptid = await response.Content.ReadFromJsonAsync<CryptidResponse>();
        return cryptid!.Id;
    }

    private async Task<HttpResponseMessage> ReportSightingAsync(Guid cryptidId, Guid? investigatorId = null)
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, $"/v1/cryptids/{cryptidId}/sightings")
        {
            Content = JsonContent.Create(new
            {
                latitude = 38.42,
                longitude = -82.13,
                description = "A large winged figure.",
                observedAt = DateTimeOffset.UtcNow.AddDays(-1)
            })
        };
        requestMessage.Headers.Add("X-Investigator-Id", (investigatorId ?? Guid.NewGuid()).ToString());

        return await _client.SendAsync(requestMessage);
    }


    [Fact]
    public async Task ReportSighting_WithValidData_Returns201WithLocation()
    {
        var cryptidId = await CreateCryptidAsync();

        var response = await ReportSightingAsync(cryptidId);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var sighting = await response.Content.ReadFromJsonAsync<SightingResponse>();
        Assert.NotNull(sighting);
        Assert.Equal("Submitted", sighting.Status);
    }

    [Fact]
    public async Task ReportSighting_ForNonexistentCryptid_Returns404()
    {
        var response = await ReportSightingAsync(Guid.NewGuid());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ReportSighting_WithoutInvestigatorHeader_Returns400()
    {
        var cryptidId = await CreateCryptidAsync();

        var requestMessage = new HttpRequestMessage(HttpMethod.Post, $"/v1/cryptids/{cryptidId}/sightings")
        {
            Content = JsonContent.Create(new
            {
                latitude = 1.0,
                longitude = 1.0,
                description = "No investigator.",
                observedAt = DateTimeOffset.UtcNow.AddDays(-1)
            })
        };

        var response = await _client.SendAsync(requestMessage);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Verification_IllegalTransition_Returns409()
    {
        var cryptidId = await CreateCryptidAsync();
        var sighting = await (await ReportSightingAsync(cryptidId))
            .Content.ReadFromJsonAsync<SightingResponse>();

        var etag = await GetEtagAsync(sighting!.Id);
        var response = await PutVerificationAsync(sighting.Id, "Verified", etag);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Verification_WithoutIfMatch_Returns428()
    {
        var cryptidId = await CreateCryptidAsync();
        var sighting = await (await ReportSightingAsync(cryptidId))
            .Content.ReadFromJsonAsync<SightingResponse>();

        var response = await PutVerificationAsync(sighting!.Id, "UnderReview", ifMatch: null);

        Assert.Equal(HttpStatusCode.PreconditionRequired, response.StatusCode);
    }

    [Fact]
    public async Task Verification_WithStaleIfMatch_Returns412()
    {
        var cryptidId = await CreateCryptidAsync();
        var sighting = await (await ReportSightingAsync(cryptidId))
            .Content.ReadFromJsonAsync<SightingResponse>();

        // Capture the original ETag, then change the resource.
        var staleEtag = await GetEtagAsync(sighting!.Id);
        var firstUpdate = await PutVerificationAsync(sighting.Id, "UnderReview", staleEtag);
        Assert.Equal(HttpStatusCode.OK, firstUpdate.StatusCode);

        // Now reuse the STALE etag for a second update.
        var response = await PutVerificationAsync(sighting.Id, "Verified", staleEtag);

        Assert.Equal(HttpStatusCode.PreconditionFailed, response.StatusCode);
    }

    [Fact]
    public async Task Verification_LegalPath_Succeeds()
    {
        var cryptidId = await CreateCryptidAsync();
        var sighting = await (await ReportSightingAsync(cryptidId))
            .Content.ReadFromJsonAsync<SightingResponse>();

        var etag1 = await GetEtagAsync(sighting!.Id);
        var toReview = await PutVerificationAsync(sighting.Id, "UnderReview", etag1);
        Assert.Equal(HttpStatusCode.OK, toReview.StatusCode);

        var etag2 = await GetEtagAsync(sighting.Id);
        var toVerified = await PutVerificationAsync(sighting.Id, "Verified", etag2);
        Assert.Equal(HttpStatusCode.OK, toVerified.StatusCode);

        var final = await toVerified.Content.ReadFromJsonAsync<SightingResponse>();
        Assert.Equal("Verified", final!.Status);
    }


    private async Task<string?> GetEtagAsync(Guid sightingId)
    {
        var response = await _client.GetAsync($"/v1/sightings/{sightingId}");
        return response.Headers.ETag?.ToString();
    }

    private async Task<HttpResponseMessage> PutVerificationAsync(Guid sightingId, string status, string? ifMatch)
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Put, $"/v1/sightings/{sightingId}/verification")
        {
            Content = JsonContent.Create(new { status })
        };
        if (ifMatch is not null)
            requestMessage.Headers.TryAddWithoutValidation("If-Match", ifMatch);

        return await _client.SendAsync(requestMessage);
    }
}