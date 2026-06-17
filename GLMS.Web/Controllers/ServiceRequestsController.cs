using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GLMS.Web.Models.Enums;
using GLMS.Web.Services;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Controllers;

[Authorize]
public class ServiceRequestsController : Controller
{
    private readonly ApiClient _api;

    public ServiceRequestsController(ApiClient api) => _api = api;

    public async Task<IActionResult> Index() => View(await _api.GetServiceRequestsAsync());

    public async Task<IActionResult> Details(int id)
    {
        var request = await _api.GetServiceRequestAsync(id);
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
            await _api.CreateServiceRequestAsync(model);
            TempData["Success"] = "Service request created.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateContractsAsync();
            await PopulateRateAsync(model);
            return View(model);
        }
    }

    private async Task PopulateContractsAsync()
    {
        var contracts = await _api.FilterContractsAsync(null, null, null);
        var eligible = contracts.Where(c => c.Status == ContractStatus.Active)
            .Select(c => new { c.Id, Label = $"#{c.Id} - {c.Client?.Name} ({c.ServiceLevel})" });
        ViewBag.Contracts = new SelectList(eligible, "Id", "Label");
    }

    private async Task PopulateRateAsync(ServiceRequestViewModel model)
    {
        var (rate, _, error) = await _api.ConvertUsdToZarAsync(1m);
        if (rate.HasValue)
        {
            model.PreviewZar = Math.Round(model.CostUSD * rate.Value, 2, MidpointRounding.AwayFromZero);
            ViewBag.Rate = rate;
        }
        else
        {
            model.ConversionError = error;
        }
    }
}
