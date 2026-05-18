using Microsoft.EntityFrameworkCore;
using GLMS.Web.Models;
using GLMS.Web.Models.Enums;

namespace GLMS.Web.Data;

// EF Core DbContext for GLMS. All fluent configuration and seed data live here so the
// domain models stay free of EF-specific attributes beyond simple validation annotations.
public class GlmsDbContext : DbContext
{
    public GlmsDbContext(DbContextOptions<GlmsDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ----- Client ---------------------------------------------------------------
        modelBuilder.Entity<Client>(b =>
        {
            b.Property(c => c.Name).IsRequired().HasMaxLength(200);
            b.Property(c => c.ContactEmail).IsRequired().HasMaxLength(150);
            b.Property(c => c.ContactPhone).HasMaxLength(40);
            b.Property(c => c.Region).HasMaxLength(80);
        });

        // ----- Contract -------------------------------------------------------------
        modelBuilder.Entity<Contract>(b =>
        {
            b.Property(c => c.ServiceLevel).IsRequired().HasMaxLength(100);
            b.Property(c => c.SignedAgreementPath).HasMaxLength(500);

            // Restrict delete: a client with contracts cannot be deleted accidentally.
            b.HasOne(c => c.Client)
                .WithMany(cl => cl.Contracts)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- ServiceRequest -------------------------------------------------------
        modelBuilder.Entity<ServiceRequest>(b =>
        {
            b.Property(s => s.Description).IsRequired().HasMaxLength(500);
            b.Property(s => s.CostUSD).HasColumnType("decimal(18,2)");
            b.Property(s => s.CostZAR).HasColumnType("decimal(18,2)");

            // Restrict delete: keep referential integrity if a contract still has requests.
            b.HasOne(s => s.Contract)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(s => s.ContractId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- Seed data ------------------------------------------------------------
        modelBuilder.Entity<Client>().HasData(
            new Client
            {
                Id = 1,
                Name = "TechMove Europe",
                ContactEmail = "europe@techmove.com",
                ContactPhone = "+44 20 7946 0958",
                Region = "Europe"
            },
            new Client
            {
                Id = 2,
                Name = "TechMove Asia",
                ContactEmail = "asia@techmove.com",
                ContactPhone = "+65 6123 4567",
                Region = "Asia Pacific"
            });

        modelBuilder.Entity<Contract>().HasData(
            new Contract
            {
                Id = 1,
                ClientId = 1,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 12, 31),
                Status = ContractStatus.Active,
                ServiceLevel = "Premium"
            },
            new Contract
            {
                Id = 2,
                ClientId = 1,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 12, 31),
                Status = ContractStatus.Expired,
                ServiceLevel = "Standard"
            },
            new Contract
            {
                Id = 3,
                ClientId = 2,
                StartDate = new DateTime(2026, 6, 1),
                EndDate = new DateTime(2027, 5, 31),
                Status = ContractStatus.Draft,
                ServiceLevel = "Basic"
            });
    }
}
