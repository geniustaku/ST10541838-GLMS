using GLMS.Api.Models;
using GLMS.Api.Repositories.Interfaces;
using GLMS.Api.Services.Interfaces;

namespace GLMS.Api.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _repo;

    public ClientService(IClientRepository repo) => _repo = repo;

    public Task<IEnumerable<Client>> GetAllAsync() => _repo.GetAllAsync();

    public Task<Client?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public Task CreateAsync(Client client) => _repo.AddAsync(client);

    public Task UpdateAsync(Client client) => _repo.UpdateAsync(client);

    public async Task DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return;
        if (existing.Contracts.Any())
            throw new InvalidOperationException("Cannot delete a client that still has contracts.");
        await _repo.DeleteAsync(id);
    }
}
