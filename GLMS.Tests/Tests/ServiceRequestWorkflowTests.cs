using Moq;
using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.Repositories.Interfaces;
using GLMS.Web.Services;
using GLMS.Web.Services.Interfaces;
using GLMS.Web.ViewModels;
using Xunit;

namespace GLMS.Tests.Tests;

// Verifies the workflow rule documented in Part 1 §3 / Part 2 brief:
//   A ServiceRequest may only be raised against an Active contract.
public class ServiceRequestWorkflowTests
{
    private static ServiceRequestService BuildService(Contract? contract, decimal zarRate = 18.5m)
    {
        var contracts = new Mock<IContractRepository>();
        contracts.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                 .ReturnsAsync(contract);

        var requests = new Mock<IServiceRequestRepository>();
        requests.Setup(r => r.AddAsync(It.IsAny<ServiceRequest>()))
                .Returns(Task.CompletedTask);

        var currency = new Mock<ICurrencyService>();
        currency.Setup(c => c.ConvertUsdToZarAsync(It.IsAny<decimal>()))
                .ReturnsAsync((decimal amt) => CurrencyConversionResult.Ok(amt * zarRate, zarRate));

        return new ServiceRequestService(requests.Object, contracts.Object, currency.Object);
    }

    [Fact]
    public async Task CreateAsync_ActiveContract_Succeeds()
    {
        var contract = new Contract { Id = 1, Status = ContractStatus.Active };
        var service = BuildService(contract);

        var request = await service.CreateAsync(new ServiceRequestViewModel
        {
            ContractId = 1,
            Description = "Cross-border haulage Lisbon → Madrid",
            CostUSD = 100m
        });

        Assert.NotNull(request);
        Assert.Equal(100m, request.CostUSD);
        Assert.Equal(1850m, request.CostZAR); // 100 * 18.5 mock rate
        Assert.Equal(ServiceRequestStatus.Pending, request.Status);
    }

    [Fact]
    public async Task CreateAsync_ExpiredContract_Throws()
    {
        var service = BuildService(new Contract { Id = 1, Status = ContractStatus.Expired });

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new ServiceRequestViewModel { ContractId = 1, Description = "x", CostUSD = 10m }));

        Assert.Contains("expired", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAsync_OnHoldContract_Throws()
    {
        var service = BuildService(new Contract { Id = 1, Status = ContractStatus.OnHold });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new ServiceRequestViewModel { ContractId = 1, Description = "x", CostUSD = 10m }));
    }

    [Fact]
    public async Task CreateAsync_DraftContract_Throws()
    {
        var service = BuildService(new Contract { Id = 1, Status = ContractStatus.Draft });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new ServiceRequestViewModel { ContractId = 1, Description = "x", CostUSD = 10m }));
    }

    [Fact]
    public async Task CreateAsync_MissingContract_Throws()
    {
        var service = BuildService(null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new ServiceRequestViewModel { ContractId = 99, Description = "x", CostUSD = 10m }));
    }
}
