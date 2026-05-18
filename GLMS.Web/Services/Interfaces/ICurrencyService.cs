namespace GLMS.Web.Services.Interfaces;

public interface ICurrencyService
{
    Task<CurrencyConversionResult> ConvertUsdToZarAsync(decimal amount);
}
