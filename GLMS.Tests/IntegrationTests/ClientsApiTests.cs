using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GLMS.Api.Models;
using Xunit;

namespace GLMS.Tests.IntegrationTests;

public class ClientsApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ClientsApiTests(ApiFactory factory) => _factory = factory;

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
    public async Task CreateThenRead_NewClient_PersistsCorrectly()
    {
        var client = await AuthedClientAsync();

        var payload = new Client
        {
            Name = "Polaris Freight",
            ContactEmail = "ops@polaris.test",
            ContactPhone = "+27 21 555 0102",
            Region = "Western Cape"
        };

        var createRes = await client.PostAsJsonAsync("/api/clients", payload);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);

        var created = await createRes.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();

        var getRes = await client.GetAsync($"/api/clients/{id}");
        Assert.Equal(HttpStatusCode.OK, getRes.StatusCode);

        var fetched = await getRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Polaris Freight", fetched.GetProperty("name").GetString());
    }

    [Fact]
    public async Task GetClient_InvalidId_Returns404()
    {
        var client = await AuthedClientAsync();
        var res = await client.GetAsync("/api/clients/9999");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }
}
