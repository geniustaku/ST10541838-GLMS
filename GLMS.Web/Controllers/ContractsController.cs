using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GLMS.Web.Models.Enums;
using GLMS.Web.Services.Interfaces;
using GLMS.Web.ViewModels;

namespace GLMS.Web.Controllers;

[Authorize]
public class ContractsController : Controller
{
    private readonly IContractService _contracts;
    private readonly IClientService _clients;

    public ContractsController(IContractService contracts, IClientService clients)
    {
        _contracts = contracts;
        _clients = clients;
    }

    public async Task<IActionResult> Index(DateTime? from, DateTime? to, ContractStatus? status)
    {
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        var contracts = await _contracts.FilterAsync(from, to, status);
        return View(contracts);
    }

    public async Task<IActionResult> Details(int id)
    {
        var contract = await _contracts.GetByIdAsync(id);
        if (contract == null) return NotFound();
        return View(contract);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateClientsAsync();
        return View(new ContractViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractViewModel model, IFormFile? signedAgreement)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClientsAsync();
            return View(model);
        }

        try
        {
            await _contracts.CreateAsync(model, signedAgreement);
            TempData["Success"] = "Contract created.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateClientsAsync();
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var contract = await _contracts.GetByIdAsync(id);
        if (contract == null) return NotFound();

        await PopulateClientsAsync();
        return View(new ContractViewModel
        {
            Id = contract.Id,
            ClientId = contract.ClientId,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Status = contract.Status,
            ServiceLevel = contract.ServiceLevel,
            ExistingAgreementPath = contract.SignedAgreementPath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ContractViewModel model, IFormFile? signedAgreement)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateClientsAsync();
            return View(model);
        }

        try
        {
            await _contracts.UpdateAsync(model, signedAgreement);
            TempData["Success"] = "Contract updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateClientsAsync();
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var contract = await _contracts.GetByIdAsync(id);
        if (contract == null) return NotFound();
        ViewBag.RequestCount = contract.ServiceRequests.Count;
        return View(contract);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _contracts.DeleteAsync(id);
            TempData["Success"] = "Contract deleted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, ContractStatus newStatus)
    {
        try
        {
            await _contracts.UpdateStatusAsync(id, newStatus);
            TempData["Success"] = $"Status changed to {newStatus}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateClientsAsync()
    {
        var clients = await _clients.GetAllAsync();
        ViewBag.Clients = new SelectList(clients, "Id", "Name");
    }
}
