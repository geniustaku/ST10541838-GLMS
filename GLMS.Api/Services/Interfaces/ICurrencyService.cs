namespace GLMS.Api.Services.Interfaces;

public interface ICurrencyService
{
    Task<CurrencyConversionResult> ConvertUsdToZarAsync(decimal amount);
}
