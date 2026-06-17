using Microsoft.EntityFrameworkCore;
using GLMS.Api.Data;
using GLMS.Api.Models;
using GLMS.Api.Repositories.Interfaces;

namespace GLMS.Api.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly GlmsDbContext _context;

    public ClientRepository(GlmsDbContext context) => _context = context;

    public async Task<IEnumerable<Client>> GetAllAsync() =>
        await _context.Clients.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public async Task<Client?> GetByIdAsync(int id) =>
        await _context.Clients
            .Include(c => c.Contracts)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Client client)
    {
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _context.Clients.FindAsync(id);
        if (existing == null) return;
        _context.Clients.Remove(existing);
        await _context.SaveChangesAsync();
    }
}
