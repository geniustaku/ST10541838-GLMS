using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Web.Models;
using GLMS.Web.Services;

namespace GLMS.Web.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly ApiClient _api;

    public ClientsController(ApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        var clients = await _api.GetClientsAsync();
        return View(clients);
    }

    public async Task<IActionResult> Details(int id)
    {
        var client = await _api.GetClientAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    public IActionResult Create() => View(new Client());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (!ModelState.IsValid) return View(client);
        try
        {
            await _api.CreateClientAsync(client);
            TempData["Success"] = $"Client \"{client.Name}\" created.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(client);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = await _api.GetClientAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Client client)
    {
        if (id != client.Id) return NotFound();
        if (!ModelState.IsValid) return View(client);

        try
        {
            await _api.UpdateClientAsync(client);
            TempData["Success"] = "Client updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(client);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var client = await _api.GetClientAsync(id);
        if (client == null) return NotFound();
        ViewBag.ContractCount = client.Contracts.Count;
        return View(client);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _api.DeleteClientAsync(id);
            TempData["Success"] = "Client deleted.";
        }
        catch (ApiException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
