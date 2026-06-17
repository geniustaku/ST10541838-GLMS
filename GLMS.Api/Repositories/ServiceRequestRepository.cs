using Microsoft.EntityFrameworkCore;
using GLMS.Api.Data;
using GLMS.Api.Models;
using GLMS.Api.Repositories.Interfaces;

namespace GLMS.Api.Repositories;

public class ServiceRequestRepository : IServiceRequestRepository
{
    private readonly GlmsDbContext _context;

    public ServiceRequestRepository(GlmsDbContext context) => _context = context;

    public async Task<IEnumerable<ServiceRequest>> GetAllAsync() =>
        await _context.ServiceRequests
            .Include(s => s.Contract).ThenInclude(c => c!.Client)
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

    public async Task<ServiceRequest?> GetByIdAsync(int id) =>
        await _context.ServiceRequests
            .Include(s => s.Contract).ThenInclude(c => c!.Client)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<IEnumerable<ServiceRequest>> GetByContractAsync(int contractId) =>
        await _context.ServiceRequests
            .Where(s => s.ContractId == contractId)
            .OrderByDescending(s => s.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

    public async Task AddAsync(ServiceRequest request)
    {
        _context.ServiceRequests.Add(request);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ServiceRequest request)
    {
        _context.ServiceRequests.Update(request);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _context.ServiceRequests.FindAsync(id);
        if (existing == null) return;
        _context.ServiceRequests.Remove(existing);
        await _context.SaveChangesAsync();
    }
}
