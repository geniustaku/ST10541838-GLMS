using GLMS.Web.Models;

namespace GLMS.Web.Observers;

// Observer that writes a status-change notification through the application logger.
public class NotificationObserver : IContractObserver
{
    private readonly ILogger<NotificationObserver> _logger;

    public NotificationObserver(ILogger<NotificationObserver> logger) => _logger = logger;

    public void OnStatusChanged(Contract contract)
    {
        _logger.LogInformation(
            "[NOTIFICATION] Contract #{ContractId} status changed to {Status}",
            contract.Id, contract.Status);
    }
}
