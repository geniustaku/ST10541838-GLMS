using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GLMS.Api.Dtos;
using GLMS.Api.Models.Enums;
using Xunit;

namespace GLMS.Tests.IntegrationTests;

public class ContractsApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public ContractsApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> AuthedClientAsync()
    {
        var client = _factory.CreateClient();
        var loginRes = await client.PostAsJsonAsync("/api/auth/login", new { username = "admin", password = "Admin123" });
        loginRes.EnsureSuccessStatusCode();
        var body = await loginRes.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task GetContracts_ReturnsOkWithJsonList()
    {
        var client = await AuthedClientAsync();
        var response = await client.GetAsync("/api/contracts");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("application/json", response.Content.Headers.ContentType?.MediaType ?? string.Empty);

        var contracts = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, contracts.ValueKind);
    }

    [Fact]
    public async Task GetContract_ByInvalidId_Returns404()
    {
        var client = await AuthedClientAsync();
        var response = await client.GetAsync("/api/contracts/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateContract_WithValidPayload_Returns201AndLocation()
    {
        var client = await AuthedClientAsync();
        var payload = new ContractDto
        {
            ClientId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddYears(1),
            Status = ContractStatus.Draft,
            ServiceLevel = "Silver"
        };

        var response = await client.PostAsJsonAsync("/api/contracts", payload);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task CreateThenRead_PersistsAndReturnsSameContract()
    {
        var client = await AuthedClientAsync();

        var payload = new ContractDto
        {
            ClientId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddYears(1),
            Status = ContractStatus.Draft,
            ServiceLevel = "Platinum"
        };

        var createRes = await client.PostAsJsonAsync("/api/contracts", payload);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);

        var created = await createRes.Content.ReadFromJsonAsync<JsonElement>();
        var createdId = created.GetProperty("id").GetInt32();
        Assert.True(createdId > 0);

        var getRes = await client.GetAsync($"/api/contracts/{createdId}");
        Assert.Equal(HttpStatusCode.OK, getRes.StatusCode);

        var fetched = await getRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Platinum", fetched.GetProperty("serviceLevel").GetString());
        Assert.Equal(1, fetched.GetProperty("clientId").GetInt32());
    }

    [Fact]
    public async Task PatchStatus_FromDraftToActive_ReturnsOkAndStatusChanged()
    {
        var client = await AuthedClientAsync();

        var createRes = await client.PostAsJsonAsync("/api/contracts", new ContractDto
        {
            ClientId = 1,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddYears(1),
            Status = ContractStatus.Draft,
            ServiceLevel = "Bronze"
        });
        createRes.EnsureSuccessStatusCode();
        var createdId = (await createRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        var patchRes = await client.PatchAsJsonAsync($"/api/contracts/{createdId}/status", new { newStatus = "Active" });
        Assert.Equal(HttpStatusCode.OK, patchRes.StatusCode);

        var refreshed = await client.GetFromJsonAsync<JsonElement>($"/api/contracts/{createdId}");
        Assert.Equal((int)ContractStatus.Active, refreshed.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task PatchStatus_InvalidValue_Returns400()
    {
        var client = await AuthedClientAsync();
        var res = await client.PatchAsJsonAsync("/api/contracts/1/status", new { newStatus = "GarbageStatus" });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task CreateContract_InvalidPayload_Returns400()
    {
        var client = await AuthedClientAsync();
        var res = await client.PostAsJsonAsync("/api/contracts", new { clientId = 1 });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }
}
