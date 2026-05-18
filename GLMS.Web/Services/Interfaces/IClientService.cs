using GLMS.Web.Models;

namespace GLMS.Web.Services.Interfaces;

public interface IClientService
{
    Task<IEnumerable<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(int id);
    Task CreateAsync(Client client);
    Task UpdateAsync(Client client);
    Task DeleteAsync(int id);
}
