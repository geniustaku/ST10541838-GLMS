namespace GLMS.Web.Models.Enums;

// Lifecycle states a Contract moves through. Drives workflow rules in the service layer
// (e.g. a ServiceRequest can only be raised against an Active contract).
public enum ContractStatus
{
    Draft,
    Active,
    Expired,
    OnHold
}
