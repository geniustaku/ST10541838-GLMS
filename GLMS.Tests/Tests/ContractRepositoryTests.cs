using Microsoft.EntityFrameworkCore;
using GLMS.Api.Data;
using GLMS.Api.Models;
using GLMS.Api.Models.Enums;
using GLMS.Api.Repositories;
using Xunit;

namespace GLMS.Tests.Tests;

// Exercises ContractRepository against an EF Core in-memory database so the LINQ
// composition inside the repository is verified without needing a real SQL Server.
public class ContractRepositoryTests
{
    private static GlmsDbContext BuildContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<GlmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new GlmsDbContext(options);
    }

    private static async Task SeedAsync(GlmsDbContext ctx)
    {
        ctx.Clients.Add(new Client
        {
            Id = 1, Name = "TechMove Europe", ContactEmail = "europe@techmove.com",
            ContactPhone = "+44", Region = "Europe"
        });

        ctx.Contracts.AddRange(
            new Contract { Id = 1, ClientId = 1, ServiceLevel = "Premium",
                StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31),
                Status = ContractStatus.Active },
            new Contract { Id = 2, ClientId = 1, ServiceLevel = "Standard",
                StartDate = new DateTime(2025, 1, 1), EndDate = new DateTime(2025, 12, 31),
                Status = ContractStatus.Expired },
            new Contract { Id = 3, ClientId = 1, ServiceLevel = "Basic",
                StartDate = new DateTime(2027, 1, 1), EndDate = new DateTime(2027, 12, 31),
                Status = ContractStatus.Draft });

        await ctx.SaveChangesAsync();
    }

    [Fact]
    public async Task FilterContracts_ByStatus_ReturnsCorrect()
    {
        using var ctx = BuildContext(nameof(FilterContracts_ByStatus_ReturnsCorrect));
        await SeedAsync(ctx);
        var repo = new ContractRepository(ctx);

        var result = (await repo.FilterAsync(null, null, ContractStatus.Active)).ToList();

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(ContractStatus.Active, result[0].Status);
    }

    [Fact]
    public async Task FilterContracts_ByDateRange_ReturnsCorrect()
    {
        using var ctx = BuildContext(nameof(FilterContracts_ByDateRange_ReturnsCorrect));
        await SeedAsync(ctx);
        var repo = new ContractRepository(ctx);

        var result = (await repo.FilterAsync(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 12, 31),
            null)).ToList();

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public async Task GetContractById_ValidId_ReturnsContract()
    {
        using var ctx = BuildContext(nameof(GetContractById_ValidId_ReturnsContract));
        await SeedAsync(ctx);
        var repo = new ContractRepository(ctx);

        var contract = await repo.GetByIdAsync(1);

        Assert.NotNull(contract);
        Assert.Equal(1, contract!.Id);
        Assert.Equal("Premium", contract.ServiceLevel);
    }

    [Fact]
    public async Task GetContractById_InvalidId_ReturnsNull()
    {
        using var ctx = BuildContext(nameof(GetContractById_InvalidId_ReturnsNull));
        await SeedAsync(ctx);
        var repo = new ContractRepository(ctx);

        var contract = await repo.GetByIdAsync(999);

        Assert.Null(contract);
    }
}
