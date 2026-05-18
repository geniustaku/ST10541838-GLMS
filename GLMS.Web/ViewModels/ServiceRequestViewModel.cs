using System.ComponentModel.DataAnnotations;
using GLMS.Web.Models;
using GLMS.Web.Models.Enums;

namespace GLMS.Web.ViewModels;

public class ServiceRequestViewModel
{
    public int Id { get; set; }

    [Required, Display(Name = "Contract")]
    public int ContractId { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required, Range(0.01, 1_000_000)]
    [Display(Name = "Cost (USD)")]
    public decimal CostUSD { get; set; }

    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;

    // Populated by controller actions for display on the form.
    public Contract? Contract { get; set; }
    public decimal? PreviewZar { get; set; }
    public string? ConversionError { get; set; }
}
