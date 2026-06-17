using System.ComponentModel.DataAnnotations;
using GLMS.Web.Models.Enums;

namespace GLMS.Web.Models;

public class Contract
{
    public int Id { get; set; }

    [Display(Name = "Client")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    [Display(Name = "Start Date"), DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Display(Name = "End Date"), DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    public ContractStatus Status { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Service Level")]
    public string ServiceLevel { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Signed Agreement")]
    public string? SignedAgreementPath { get; set; }

    public List<ServiceRequest> ServiceRequests { get; set; } = new();

    public bool IsActive() => Status == ContractStatus.Active;
}
