using Moq;
using GLMS.Web.Services;
using GLMS.Web.Services.Interfaces;
using Xunit;

namespace GLMS.Tests.Tests;

// Verifies the Strategy pattern: CurrencyConverter delegates to whichever ICurrencyStrategy
// is configured. We mock the strategy so the tests don't hit the real API.
public class CurrencyConverterTests
{
    [Fact]
    public async Task ExecuteAsync_ValidAmount_ReturnsExpectedZar()
    {
        // Arrange
        const decimal amount = 100m;
        const decimal rate = 18.5m;
        const decimal expected = amount * rate;

        var strategy = new Mock<ICurrencyStrategy>();
        strategy.Setup(s => s.ConvertAsync("USD", "ZAR", amount))
                .ReturnsAsync(CurrencyConversionResult.Ok(expected, rate));

        var converter = new CurrencyConverter(strategy.Object);

        // Act
        var result = await converter.ExecuteAsync("USD", "ZAR", amount);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(expected, result.Amount);
        Assert.Equal(rate, result.Rate);
    }

    [Fact]
    public async Task ExecuteAsync_ZeroAmount_ReturnsZero()
    {
        // Arrange
        var strategy = new Mock<ICurrencyStrategy>();
        strategy.Setup(s => s.ConvertAsync(It.IsAny<string>(), It.IsAny<string>(), 0m))
                .ReturnsAsync(CurrencyConversionResult.Ok(0m, 18.5m));
        var converter = new CurrencyConverter(strategy.Object);

        // Act
        var result = await converter.ExecuteAsync("USD", "ZAR", 0m);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(0m, result.Amount);
    }

    [Fact]
    public async Task ExecuteAsync_StrategyFails_ReturnsFailure()
    {
        // Arrange — simulate the upstream API being unreachable.
        var strategy = new Mock<ICurrencyStrategy>();
        strategy.Setup(s => s.ConvertAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>()))
                .ReturnsAsync(CurrencyConversionResult.Fail("API unavailable"));
        var converter = new CurrencyConverter(strategy.Object);

        // Act
        var result = await converter.ExecuteAsync("USD", "ZAR", 100m);

        // Assert — caller can show the error to the UI without an exception.
        Assert.False(result.Success);
        Assert.Equal("API unavailable", result.Error);
    }

    [Fact]
    public async Task SetStrategy_SwitchesProviderAtRuntime()
    {
        // Arrange — two distinct strategies returning different rates.
        var primary = new Mock<ICurrencyStrategy>();
        primary.Setup(s => s.ConvertAsync(It.IsAny<string>(), It.IsAny<string>(), 1m))
               .ReturnsAsync(CurrencyConversionResult.Ok(18m, 18m));

        var fallback = new Mock<ICurrencyStrategy>();
        fallback.Setup(s => s.ConvertAsync(It.IsAny<string>(), It.IsAny<string>(), 1m))
                .ReturnsAsync(CurrencyConversionResult.Ok(19m, 19m));

        var converter = new CurrencyConverter(primary.Object);

        // Act + Assert — switch strategy and confirm the new one is used.
        converter.SetStrategy(fallback.Object);
        var result = await converter.ExecuteAsync("USD", "ZAR", 1m);
        Assert.Equal(19m, result.Amount);
    }
}
