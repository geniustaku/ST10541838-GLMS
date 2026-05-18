using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.Observers;
using GLMS.Web.Repositories.Interfaces;
using GLMS.Web.Services.Interfaces;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Services;

// Contract business logic. Controllers depend on this interface, never on the repository directly.
public class ContractService : IContractService
{
    private readonly IContractRepository _repo;
    private readonly ContractSubject _subject;
    private readonly IWebHostEnvironment _env;

    public ContractService(IContractRepository repo, ContractSubject subject, IWebHostEnvironment env)
    {
        _repo = repo;
        _subject = subject;
        _env = env;
    }

    public Task<IEnumerable<Contract>> GetAllAsync() => _repo.GetAllAsync();

    public Task<Contract?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public Task<IEnumerable<Contract>> FilterAsync(DateTime? from, DateTime? to, ContractStatus? status) =>
        _repo.FilterAsync(from, to, status);

    public async Task<Contract> CreateAsync(ContractViewModel model, IFormFile? signedAgreement)
    {
        if (model.EndDate <= model.StartDate)
            throw new InvalidOperationException("End date must be after start date.");

        var contract = new Contract
        {
            ClientId = model.ClientId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status,
            ServiceLevel = model.ServiceLevel
        };

        if (signedAgreement is { Length: > 0 })
        {
            contract.SignedAgreementPath = await SavePdfAsync(signedAgreement);
        }

        await _repo.AddAsync(contract);
        _subject.NotifyAll(contract);
        return contract;
    }

    public async Task<Contract> UpdateAsync(ContractViewModel model, IFormFile? signedAgreement)
    {
        var existing = await _repo.GetByIdAsync(model.Id)
            ?? throw new InvalidOperationException("Contract not found.");

        if (model.EndDate <= model.StartDate)
            throw new InvalidOperationException("End date must be after start date.");

        var statusChanged = existing.Status != model.Status;

        existing.ClientId = model.ClientId;
        existing.StartDate = model.StartDate;
        existing.EndDate = model.EndDate;
        existing.ServiceLevel = model.ServiceLevel;

        if (signedAgreement is { Length: > 0 })
        {
            existing.SignedAgreementPath = await SavePdfAsync(signedAgreement);
        }

        if (statusChanged)
        {
            _subject.ChangeStatus(existing, model.Status);
        }

        await _repo.UpdateAsync(existing);
        return existing;
    }

    public async Task UpdateStatusAsync(int contractId, ContractStatus newStatus)
    {
        var contract = await _repo.GetByIdAsync(contractId)
            ?? throw new InvalidOperationException("Contract not found.");

        if (contract.Status == newStatus) return;

        _subject.ChangeStatus(contract, newStatus);
        await _repo.UpdateAsync(contract);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Contract not found.");

        if (existing.ServiceRequests.Any())
            throw new InvalidOperationException("Cannot delete a contract that has service requests.");

        await _repo.DeleteAsync(id);
    }

    // PDF upload helper. Static so unit tests can exercise validation without resolving the service.
    public static async Task<string> SavePdfAsync(IFormFile file, string? webRootPath = null)
    {
        if (file == null) throw new InvalidOperationException("No file provided.");

        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (extension != ".pdf")
            throw new InvalidOperationException("Only PDF files are allowed.");

        var root = webRootPath ?? Directory.GetCurrentDirectory();
        var uploadPath = Path.Combine(root, "uploads");
        Directory.CreateDirectory(uploadPath);

        var fileName = $"{Guid.NewGuid()}.pdf";
        var filePath = Path.Combine(uploadPath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }

    private Task<string> SavePdfAsync(IFormFile file) => SavePdfAsync(file, _env.WebRootPath);
}
