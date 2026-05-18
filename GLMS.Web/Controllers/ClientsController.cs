using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Web.Models;
using GLMS.Web.Services.Interfaces;

namespace GLMS.Web.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly IClientService _clients;

    public ClientsController(IClientService clients) => _clients = clients;

    public async Task<IActionResult> Index() => View(await _clients.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var client = await _clients.GetByIdAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    public IActionResult Create() => View(new Client());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (!ModelState.IsValid) return View(client);
        await _clients.CreateAsync(client);
        TempData["Success"] = $"Client \"{client.Name}\" created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = await _clients.GetByIdAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Client client)
    {
        if (id != client.Id) return NotFound();
        if (!ModelState.IsValid) return View(client);
        await _clients.UpdateAsync(client);
        TempData["Success"] = "Client updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var client = await _clients.GetByIdAsync(id);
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
            await _clients.DeleteAsync(id);
            TempData["Success"] = "Client deleted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
