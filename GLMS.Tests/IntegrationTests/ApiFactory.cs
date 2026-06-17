using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GLMS.Api.Data;
using GLMS.Api.Models;
using GLMS.Api.Models.Enums;

namespace GLMS.Tests.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"glms-test-{Guid.NewGuid()}";

    public ApiFactory()
    {
        Environment.SetEnvironmentVariable("Jwt__Key", "integration-test-key-must-be-at-least-32-characters-long");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "GLMS.Api");
        Environment.SetEnvironmentVariable("Jwt__Audience", "GLMS.Web");
        Environment.SetEnvironmentVariable("Admin__Username", "admin");
        Environment.SetEnvironmentVariable("Admin__Password", "Admin123");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GlmsDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            services.AddDbContext<GlmsDbContext>(o => o.UseInMemoryDatabase(_dbName));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GlmsDbContext>();
        Seed(db);
        return host;
    }

    private static void Seed(GlmsDbContext db)
    {
        if (db.Clients.Any()) return;

        var client = new Client
        {
            Id = 1,
            Name = "Acme Logistics",
            ContactEmail = "ops@acme.test",
            ContactPhone = "+27 11 555 0100",
            Region = "Gauteng"
        };
        db.Clients.Add(client);

        db.Contracts.Add(new Contract
        {
            Id = 1,
            ClientId = 1,
            StartDate = DateTime.Today.AddMonths(-1),
            EndDate = DateTime.Today.AddYears(1),
            Status = ContractStatus.Active,
            ServiceLevel = "Gold"
        });

        db.SaveChanges();
    }
}
