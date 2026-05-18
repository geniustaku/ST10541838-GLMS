using System.ComponentModel.DataAnnotations;
using GLMS.Web.Models.Enums;

namespace GLMS.Web.ViewModels;

public class ContractViewModel
{
    public int Id { get; set; }

    [Required, Display(Name = "Client")]
    public int ClientId { get; set; }

    [Required, Display(Name = "Start Date"), DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required, Display(Name = "End Date"), DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required, StringLength(100), Display(Name = "Service Level")]
    public string ServiceLevel { get; set; } = string.Empty;

    public string? ExistingAgreementPath { get; set; }
}
