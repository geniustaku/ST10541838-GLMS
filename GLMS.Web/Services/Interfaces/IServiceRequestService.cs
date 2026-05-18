using GLMS.Web.Models;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Services.Interfaces;

public interface IServiceRequestService
{
    Task<IEnumerable<ServiceRequest>> GetAllAsync();
    Task<ServiceRequest?> GetByIdAsync(int id);
    Task<IEnumerable<ServiceRequest>> GetByContractAsync(int contractId);
    Task<ServiceRequest> CreateAsync(ServiceRequestViewModel model);
}
