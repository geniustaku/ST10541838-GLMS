using Microsoft.EntityFrameworkCore;
using GLMS.Api.Data;
using GLMS.Api.Models;
using GLMS.Api.Models.Enums;
using GLMS.Api.Repositories.Interfaces;

namespace GLMS.Api.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly GlmsDbContext _context;

    public ContractRepository(GlmsDbContext context) => _context = context;

    public async Task<IEnumerable<Contract>> GetAllAsync() =>
        await _context.Contracts
            .Include(c => c.Client)
            .AsNoTracking()
            .OrderByDescending(c => c.StartDate)
            .ToListAsync();

    public async Task<Contract?> GetByIdAsync(int id) =>
        await _context.Contracts
            .Include(c => c.Client)
            .Include(c => c.ServiceRequests)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(Contract contract)
    {
        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Contract contract)
    {
        _context.Contracts.Update(contract);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _context.Contracts.FindAsync(id);
        if (existing == null) return;
        _context.Contracts.Remove(existing);
        await _context.SaveChangesAsync();
    }

    // FilterAsync — required by the Part 1 design. LINQ composes server-side until ToListAsync().
    public async Task<IEnumerable<Contract>> FilterAsync(DateTime? startDate, DateTime? endDate, ContractStatus? status)
    {
        var query = _context.Contracts
            .Include(c => c.Client)
            .AsNoTracking()
            .AsQueryable();

        if (startDate.HasValue) query = query.Where(c => c.StartDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(c => c.EndDate <= endDate.Value);
        if (status.HasValue) query = query.Where(c => c.Status == status.Value);

        return await query.OrderByDescending(c => c.StartDate).ToListAsync();
    }
}
