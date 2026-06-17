using System.Net;
using System.Net.Http.Json;
using CryptidRegistry.Application.Common;
using CryptidRegistry.Application.Cryptids.DTOs;

namespace CryptidRegistry.Tests.Integration;

public class CryptidApiTests : IClassFixture<CryptidApiFactory>
{
    private readonly HttpClient _client;

    public CryptidApiTests(CryptidApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateCryptid_WithValidData_Returns201WithLocation()
    {
        var request = new { name = "Mothman", description = "A winged humanoid.", habitat = "Appalachia" };

        var response = await _client.PostAsJsonAsync("/v1/cryptids", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var body = await response.Content.ReadFromJsonAsync<CryptidResponse>();
        Assert.NotNull(body);
        Assert.Equal("Mothman", body.Name);
        Assert.NotEqual(Guid.Empty, body.Id);
    }

    [Fact]
    public async Task GetCryptid_WhenNotFound_Returns404()
    {
        var response = await _client.GetAsync($"/v1/cryptids/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateCryptid_WithBlankName_Returns400()
    {
        var request = new { name = "", description = "Has no name.", habitat = (string?)null };

        var response = await _client.PostAsJsonAsync("/v1/cryptids", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateThenGetCryptid_RoundTrips()
    {
        var createResponse = await _client.PostAsJsonAsync(
            "/v1/cryptids",
            new { name = "Nessie", description = "Lake monster.", habitat = "Loch Ness" });
        var created = await createResponse.Content.ReadFromJsonAsync<CryptidResponse>();

        var getResponse = await _client.GetAsync($"/v1/cryptids/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<CryptidResponse>();
        Assert.Equal(created.Id, fetched!.Id);
        Assert.Equal("Nessie", fetched.Name);
    }

    [Fact]
    public async Task ListCryptids_ReturnsPagedEnvelope()
    {
        // Ensure at least a couple exist.
        await _client.PostAsJsonAsync("/v1/cryptids", new { name = "Chupacabra", description = "Goat sucker." });
        await _client.PostAsJsonAsync("/v1/cryptids", new { name = "Yeti", description = "Snow dweller." });

        var response = await _client.GetAsync("/v1/cryptids?page=1&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadFromJsonAsync<PagedResult<CryptidResponse>>();
        Assert.NotNull(page);
        Assert.Equal(1, page.PageSize);
        Assert.Single(page.Items);
        Assert.True(page.TotalCount >= 2);
    }

    [Fact]
    public async Task ListCryptids_WithExcessivePageSize_ClampsTo100()
    {
        var response = await _client.GetAsync("/v1/cryptids?pageSize=999999");

        var page = await response.Content.ReadFromJsonAsync<PagedResult<CryptidResponse>>();
        Assert.NotNull(page);
        Assert.Equal(100, page.PageSize);
    }
}