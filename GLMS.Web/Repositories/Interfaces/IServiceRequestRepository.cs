using GLMS.Web.Models;

namespace GLMS.Web.Repositories.Interfaces;

public interface IServiceRequestRepository
{
    Task<IEnumerable<ServiceRequest>> GetAllAsync();
    Task<ServiceRequest?> GetByIdAsync(int id);
    Task<IEnumerable<ServiceRequest>> GetByContractAsync(int contractId);
    Task AddAsync(ServiceRequest request);
    Task UpdateAsync(ServiceRequest request);
    Task DeleteAsync(int id);
}
