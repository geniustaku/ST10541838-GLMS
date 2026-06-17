using System.Text.Json;
using GLMS.Api.Services.Interfaces;

namespace GLMS.Api.Services;

// Concrete currency Strategy backed by the public open.er-api.com endpoint.
public class OpenExchangeStrategy : ICurrencyStrategy
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<OpenExchangeStrategy> _logger;

    public OpenExchangeStrategy(
        HttpClient httpClient,
        IConfiguration config,
        ILogger<OpenExchangeStrategy> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;
    }

    public async Task<CurrencyConversionResult> ConvertAsync(string from, string to, decimal amount)
    {
        try
        {
            var baseUrl = _config["CurrencyApi:BaseUrl"]?.TrimEnd('/')
                ?? "https://open.er-api.com/v6/latest";
            var url = $"{baseUrl}/{from.ToUpperInvariant()}";

            using var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync();
            var doc = await JsonDocument.ParseAsync(stream);
            var root = doc.RootElement;

            if (!root.TryGetProperty("rates", out var rates))
                return CurrencyConversionResult.Fail("Response missing 'rates' field.");

            if (!rates.TryGetProperty(to.ToUpperInvariant(), out var rateProp))
                return CurrencyConversionResult.Fail($"Rate for {to} not found.");

            var rate = rateProp.GetDecimal();
            var converted = Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);

            return CurrencyConversionResult.Ok(converted, rate);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Currency conversion failed");
            return CurrencyConversionResult.Fail("Currency service is currently unavailable.");
        }
    }
}
