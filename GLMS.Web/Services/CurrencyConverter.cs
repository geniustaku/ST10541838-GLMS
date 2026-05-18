using GLMS.Web.Services.Interfaces;

namespace GLMS.Web.Services;

// Strategy pattern context. The active provider can be swapped at runtime via SetStrategy.
public class CurrencyConverter
{
    private ICurrencyStrategy _strategy;

    public CurrencyConverter(ICurrencyStrategy initialStrategy)
    {
        _strategy = initialStrategy;
    }

    public void SetStrategy(ICurrencyStrategy strategy) => _strategy = strategy;

    public Task<CurrencyConversionResult> ExecuteAsync(string from, string to, decimal amount) =>
        _strategy.ConvertAsync(from, to, amount);
}
