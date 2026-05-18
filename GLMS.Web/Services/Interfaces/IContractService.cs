using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Services.Interfaces;

public interface IContractService
{
    Task<IEnumerable<Contract>> GetAllAsync();
    Task<Contract?> GetByIdAsync(int id);
    Task<IEnumerable<Contract>> FilterAsync(DateTime? from, DateTime? to, ContractStatus? status);
    Task<Contract> CreateAsync(ContractViewModel model, IFormFile? signedAgreement);
    Task<Contract> UpdateAsync(ContractViewModel model, IFormFile? signedAgreement);
    Task UpdateStatusAsync(int contractId, ContractStatus newStatus);
    Task DeleteAsync(int id);
}
