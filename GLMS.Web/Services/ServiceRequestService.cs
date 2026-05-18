using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.Repositories.Interfaces;
using GLMS.Web.Services.Interfaces;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Services;

// Service request business rules. A request may only be raised against an Active contract.
public class ServiceRequestService : IServiceRequestService
{
    private readonly IServiceRequestRepository _repo;
    private readonly IContractRepository _contracts;
    private readonly ICurrencyService _currency;

    public ServiceRequestService(
        IServiceRequestRepository repo,
        IContractRepository contracts,
        ICurrencyService currency)
    {
        _repo = repo;
        _contracts = contracts;
        _currency = currency;
    }

    public Task<IEnumerable<ServiceRequest>> GetAllAsync() => _repo.GetAllAsync();

    public Task<ServiceRequest?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public Task<IEnumerable<ServiceRequest>> GetByContractAsync(int contractId) =>
        _repo.GetByContractAsync(contractId);

    public async Task<ServiceRequest> CreateAsync(ServiceRequestViewModel model)
    {
        var contract = await _contracts.GetByIdAsync(model.ContractId)
            ?? throw new InvalidOperationException("Selected contract was not found.");

        switch (contract.Status)
        {
            case ContractStatus.Expired:
            case ContractStatus.OnHold:
                throw new InvalidOperationException(
                    "Service requests cannot be raised against expired or on-hold contracts.");
            case ContractStatus.Draft:
                throw new InvalidOperationException(
                    "Contract must be Active before service requests can be raised.");
        }

        // ZAR is captured at creation time so the historical value remains stable as rates move.
        var conversion = await _currency.ConvertUsdToZarAsync(model.CostUSD);
        var costZar = conversion.Success ? conversion.Amount : 0m;

        var request = new ServiceRequest
        {
            ContractId = model.ContractId,
            Description = model.Description,
            CostUSD = model.CostUSD,
            CostZAR = costZar,
            Status = ServiceRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(request);
        return request;
    }
}
