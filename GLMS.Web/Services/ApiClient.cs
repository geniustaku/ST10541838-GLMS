using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Services;

public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public ApiException(string message, HttpStatusCode code) : base(message) => StatusCode = code;
}

// Typed HttpClient wrapper. Every MVC controller talks to the API through this object.
public class ApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContext;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public ApiClient(HttpClient http, IHttpContextAccessor httpContext)
    {
        _http = http;
        _httpContext = httpContext;
    }

    private void AttachBearer()
    {
        var token = _httpContext.HttpContext?.User?.FindFirst("jwt")?.Value;
        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<string?> LoginAsync(string username, string password)
    {
        var res = await _http.PostAsJsonAsync("/api/auth/login", new { username, password });
        if (res.StatusCode == HttpStatusCode.Unauthorized) return null;
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("token").GetString();
    }

    // ---------- Clients ----------
    public async Task<List<Client>> GetClientsAsync()
    {
        AttachBearer();
        return await _http.GetFromJsonAsync<List<Client>>("/api/clients", Json) ?? new List<Client>();
    }

    public async Task<Client?> GetClientAsync(int id)
    {
        AttachBearer();
        var res = await _http.GetAsync($"/api/clients/{id}");
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Client>(Json);
    }

    public async Task CreateClientAsync(Client client)
    {
        AttachBearer();
        var res = await _http.PostAsJsonAsync("/api/clients", client);
        await ThrowIfFailedAsync(res);
    }

    public async Task UpdateClientAsync(Client client)
    {
        AttachBearer();
        var res = await _http.PutAsJsonAsync($"/api/clients/{client.Id}", client);
        await ThrowIfFailedAsync(res);
    }

    public async Task DeleteClientAsync(int id)
    {
        AttachBearer();
        var res = await _http.DeleteAsync($"/api/clients/{id}");
        await ThrowIfFailedAsync(res);
    }

    // ---------- Contracts ----------
    public async Task<List<Contract>> FilterContractsAsync(DateTime? from, DateTime? to, ContractStatus? status)
    {
        AttachBearer();
        var query = new List<string>();
        if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
        if (status.HasValue) query.Add($"status={status.Value}");
        var url = "/api/contracts" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
        return await _http.GetFromJsonAsync<List<Contract>>(url, Json) ?? new List<Contract>();
    }

    public async Task<Contract?> GetContractAsync(int id)
    {
        AttachBearer();
        var res = await _http.GetAsync($"/api/contracts/{id}");
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Contract>(Json);
    }

    public async Task<Contract> CreateContractAsync(ContractViewModel model)
    {
        AttachBearer();
        var res = await _http.PostAsJsonAsync("/api/contracts", new
        {
            id = 0,
            clientId = model.ClientId,
            startDate = model.StartDate,
            endDate = model.EndDate,
            status = (int)model.Status,
            serviceLevel = model.ServiceLevel
        });
        await ThrowIfFailedAsync(res);
        return (await res.Content.ReadFromJsonAsync<Contract>(Json))!;
    }

    public async Task<Contract> UpdateContractAsync(ContractViewModel model)
    {
        AttachBearer();
        var res = await _http.PutAsJsonAsync($"/api/contracts/{model.Id}", new
        {
            id = model.Id,
            clientId = model.ClientId,
            startDate = model.StartDate,
            endDate = model.EndDate,
            status = (int)model.Status,
            serviceLevel = model.ServiceLevel,
            existingAgreementPath = model.ExistingAgreementPath
        });
        await ThrowIfFailedAsync(res);
        return (await res.Content.ReadFromJsonAsync<Contract>(Json))!;
    }

    public async Task ChangeContractStatusAsync(int id, ContractStatus newStatus)
    {
        AttachBearer();
        var res = await _http.PatchAsJsonAsync($"/api/contracts/{id}/status", new { newStatus = newStatus.ToString() });
        await ThrowIfFailedAsync(res);
    }

    public async Task DeleteContractAsync(int id)
    {
        AttachBearer();
        var res = await _http.DeleteAsync($"/api/contracts/{id}");
        await ThrowIfFailedAsync(res);
    }

    // ---------- Service Requests ----------
    public async Task<List<ServiceRequest>> GetServiceRequestsAsync(int? contractId = null)
    {
        AttachBearer();
        var url = contractId.HasValue ? $"/api/servicerequests?contractId={contractId.Value}" : "/api/servicerequests";
        return await _http.GetFromJsonAsync<List<ServiceRequest>>(url, Json) ?? new List<ServiceRequest>();
    }

    public async Task<ServiceRequest?> GetServiceRequestAsync(int id)
    {
        AttachBearer();
        var res = await _http.GetAsync($"/api/servicerequests/{id}");
        if (res.StatusCode == HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<ServiceRequest>(Json);
    }

    public async Task<ServiceRequest> CreateServiceRequestAsync(ServiceRequestViewModel model)
    {
        AttachBearer();
        var res = await _http.PostAsJsonAsync("/api/servicerequests", new
        {
            contractId = model.ContractId,
            description = model.Description,
            costUSD = model.CostUSD,
            status = (int)model.Status
        });
        await ThrowIfFailedAsync(res);
        return (await res.Content.ReadFromJsonAsync<ServiceRequest>(Json))!;
    }

    // ---------- Currency ----------
    public async Task<(decimal? rate, decimal? amountZar, string? error)> ConvertUsdToZarAsync(decimal amount)
    {
        AttachBearer();
        var res = await _http.GetAsync($"/api/currency/usd-to-zar?amount={amount}");
        if (!res.IsSuccessStatusCode) return (null, null, "Currency service unavailable");

        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        if (!body.TryGetProperty("success", out var success) || !success.GetBoolean())
        {
            return (null, null, body.TryGetProperty("error", out var err) ? err.GetString() : "Currency service unavailable");
        }
        return (body.GetProperty("rate").GetDecimal(), body.GetProperty("amount").GetDecimal(), null);
    }

    private async Task ThrowIfFailedAsync(HttpResponseMessage res)
    {
        if (res.IsSuccessStatusCode) return;
        string message;
        try
        {
            var body = await res.Content.ReadFromJsonAsync<JsonElement>();
            message = body.TryGetProperty("error", out var err) ? err.GetString() ?? res.ReasonPhrase ?? "API error" : res.ReasonPhrase ?? "API error";
        }
        catch
        {
            message = res.ReasonPhrase ?? "API error";
        }
        throw new ApiException(message, res.StatusCode);
    }
}
