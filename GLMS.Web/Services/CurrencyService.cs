using GLMS.Web.Services.Interfaces;

namespace GLMS.Web.Services;

// Facade over the Strategy-based CurrencyConverter for the common USD -> ZAR conversion.
public class CurrencyService : ICurrencyService
{
    private readonly CurrencyConverter _converter;

    public CurrencyService(CurrencyConverter converter) => _converter = converter;

    public Task<CurrencyConversionResult> ConvertUsdToZarAsync(decimal amount) =>
        _converter.ExecuteAsync("USD", "ZAR", amount);
}
