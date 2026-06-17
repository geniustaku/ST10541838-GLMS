using System.ComponentModel.DataAnnotations;
using GLMS.Api.Models.Enums;

namespace GLMS.Api.Models;

public class ServiceRequest
{
    public int Id { get; set; }

    [Display(Name = "Contract")]
    public int ContractId { get; set; }
    public Contract? Contract { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Cost (USD)")]
    public decimal CostUSD { get; set; }

    [Display(Name = "Cost (ZAR)")]
    public decimal CostZAR { get; set; }

    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;

    [Display(Name = "Created")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
