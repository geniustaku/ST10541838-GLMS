using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GLMS.Web.Models.Enums;
using GLMS.Web.Services.Interfaces;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Controllers;

[Authorize]
public class ServiceRequestsController : Controller
{
    private readonly IServiceRequestService _requests;
    private readonly IContractService _contracts;
    private readonly ICurrencyService _currency;

    public ServiceRequestsController(
        IServiceRequestService requests,
        IContractService contracts,
        ICurrencyService currency)
    {
        _requests = requests;
        _contracts = contracts;
        _currency = currency;
    }

    public async Task<IActionResult> Index() => View(await _requests.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var request = await _requests.GetByIdAsync(id);
        if (request == null) return NotFound();
        return View(request);
    }

    public async Task<IActionResult> Create(int? contractId)
    {
        var model = new ServiceRequestViewModel { ContractId = contractId ?? 0 };
        await PopulateContractsAsync();
        await PopulateRateAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateContractsAsync();
            await PopulateRateAsync(model);
            return View(model);
        }

        try
        {
            await _requests.CreateAsync(model);
            TempData["Success"] = "Service request created.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateContractsAsync();
            await PopulateRateAsync(model);
            return View(model);
        }
    }

    private async Task PopulateContractsAsync()
    {
        var contracts = await _contracts.GetAllAsync();
        // Only Active contracts are eligible — keeps the dropdown honest.
        var eligible = contracts.Where(c => c.Status == ContractStatus.Active)
            .Select(c => new { c.Id, Label = $"#{c.Id} — {c.Client?.Name} ({c.ServiceLevel})" });
        ViewBag.Contracts = new SelectList(eligible, "Id", "Label");
    }

    // Fetch a USD→ZAR sample so the form can show a live preview. Failures degrade silently —
    // the form still works, the user just doesn't see a preview.
    private async Task PopulateRateAsync(ServiceRequestViewModel model)
    {
        var sample = await _currency.ConvertUsdToZarAsync(1m);
        if (sample.Success)
        {
            model.PreviewZar = Math.Round(model.CostUSD * sample.Rate, 2, MidpointRounding.AwayFromZero);
            ViewBag.Rate = sample.Rate;
        }
        else
        {
            model.ConversionError = sample.Error;
        }
    }
}
