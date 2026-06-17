using GLMS.Api.Models;

namespace GLMS.Api.Observers;

// Observer that appends contract status changes to wwwroot/audit.log for review.
public class AuditLogObserver : IContractObserver
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<AuditLogObserver> _logger;
    private readonly object _writeLock = new();

    public AuditLogObserver(IWebHostEnvironment env, ILogger<AuditLogObserver> logger)
    {
        _env = env;
        _logger = logger;
    }

    public void OnStatusChanged(Contract contract)
    {
        try
        {
            var line = $"{DateTime.UtcNow:O} | Contract #{contract.Id} | Status -> {contract.Status}";
            var root = string.IsNullOrWhiteSpace(_env.WebRootPath)
                ? Path.Combine(_env.ContentRootPath, "wwwroot")
                : _env.WebRootPath;
            Directory.CreateDirectory(root);
            var path = Path.Combine(root, "audit.log");

            lock (_writeLock)
            {
                File.AppendAllText(path, line + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write audit log entry for contract {ContractId}", contract.Id);
        }
    }
}
