using GLMS.Api.Models;
using GLMS.Api.Models.Enums;
using GLMS.Api.Dtos;

namespace GLMS.Api.Services.Interfaces;

public interface IContractService
{
    Task<IEnumerable<Contract>> GetAllAsync();
    Task<Contract?> GetByIdAsync(int id);
    Task<IEnumerable<Contract>> FilterAsync(DateTime? from, DateTime? to, ContractStatus? status);
    Task<Contract> CreateAsync(ContractDto model, IFormFile? signedAgreement);
    Task<Contract> UpdateAsync(ContractDto model, IFormFile? signedAgreement);
    Task UpdateStatusAsync(int contractId, ContractStatus newStatus);
    Task DeleteAsync(int id);
}
