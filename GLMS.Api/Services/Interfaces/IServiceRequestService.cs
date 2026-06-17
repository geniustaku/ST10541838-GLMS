using GLMS.Api.Models;
using GLMS.Api.Dtos;

namespace GLMS.Api.Services.Interfaces;

public interface IServiceRequestService
{
    Task<IEnumerable<ServiceRequest>> GetAllAsync();
    Task<ServiceRequest?> GetByIdAsync(int id);
    Task<IEnumerable<ServiceRequest>> GetByContractAsync(int contractId);
    Task<ServiceRequest> CreateAsync(ServiceRequestDto model);
}
