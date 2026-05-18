using GLMS.Web.Models;
using GLMS.Web.Models.Enums;

namespace GLMS.Web.Observers;

// Subject in the Observer pattern. Holds the subscriber list and notifies them when a
// contract's status changes.
public class ContractSubject
{
    private readonly List<IContractObserver> _observers = new();
    private readonly object _lock = new();

    public void Subscribe(IContractObserver observer)
    {
        lock (_lock)
        {
            if (!_observers.Contains(observer)) _observers.Add(observer);
        }
    }

    public void Unsubscribe(IContractObserver observer)
    {
        lock (_lock) _observers.Remove(observer);
    }

    public void NotifyAll(Contract contract)
    {
        IContractObserver[] snapshot;
        lock (_lock) snapshot = _observers.ToArray();

        foreach (var observer in snapshot)
        {
            observer.OnStatusChanged(contract);
        }
    }

    public void ChangeStatus(Contract contract, ContractStatus newStatus)
    {
        contract.Status = newStatus;
        NotifyAll(contract);
    }
}
