using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.Services;

namespace GLMS.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApiClient _api;

    public HomeController(ApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        try
        {
            var allContracts = await _api.FilterContractsAsync(null, null, null);
            var clients = await _api.GetClientsAsync();
            var serviceRequests = await _api.GetServiceRequestsAsync();

            ViewBag.ClientCount = clients.Count;
            ViewBag.ContractCount = allContracts.Count;
            ViewBag.ActiveContracts = allContracts.Count(c => c.Status == ContractStatus.Active);
            ViewBag.RequestCount = serviceRequests.Count;

            var recent = allContracts.OrderByDescending(c => c.StartDate).Take(5).ToList();
            return View(recent);
        }
        catch (Exception)
        {
            TempData["Error"] = "Could not reach the API. Please try again shortly.";
            return View(new List<Contract>());
        }
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
