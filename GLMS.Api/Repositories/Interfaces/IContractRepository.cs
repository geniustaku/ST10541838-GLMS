using GLMS.Api.Models;
using GLMS.Api.Models.Enums;

namespace GLMS.Api.Repositories.Interfaces;

public interface IContractRepository
{
    Task<IEnumerable<Contract>> GetAllAsync();
    Task<Contract?> GetByIdAsync(int id);
    Task AddAsync(Contract contract);
    Task UpdateAsync(Contract contract);
    Task DeleteAsync(int id);
    Task<IEnumerable<Contract>> FilterAsync(DateTime? startDate, DateTime? endDate, ContractStatus? status);
}
