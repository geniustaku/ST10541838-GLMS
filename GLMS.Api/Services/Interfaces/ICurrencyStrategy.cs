namespace GLMS.Api.Services.Interfaces;

// Strategy contract for currency conversion. Concrete implementations wrap individual
// exchange-rate providers so the active provider can be swapped without changing callers.
public interface ICurrencyStrategy
{
    Task<CurrencyConversionResult> ConvertAsync(string from, string to, decimal amount);
}

public class CurrencyConversionResult
{
    public bool Success { get; init; }
    public decimal Amount { get; init; }
    public decimal Rate { get; init; }
    public string? Error { get; init; }

    public static CurrencyConversionResult Ok(decimal amount, decimal rate) =>
        new() { Success = true, Amount = amount, Rate = rate };

    public static CurrencyConversionResult Fail(string error) =>
        new() { Success = false, Error = error };
}
