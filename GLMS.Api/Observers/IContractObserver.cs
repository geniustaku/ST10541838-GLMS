using GLMS.Api.Models;

namespace GLMS.Api.Observers;

// Subscribers implement this to react to contract state transitions.
public interface IContractObserver
{
    void OnStatusChanged(Contract contract);
}
