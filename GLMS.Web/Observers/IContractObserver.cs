using GLMS.Web.Models;

namespace GLMS.Web.Observers;

// Subscribers implement this to react to contract state transitions.
public interface IContractObserver
{
    void OnStatusChanged(Contract contract);
}
