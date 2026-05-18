using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Web.Models;
using GLMS.Web.Models.Enums;
using GLMS.Web.Services.Interfaces;

namespace GLMS.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IClientService _clients;
    private readonly IContractService _contracts;
    private readonly IServiceRequestService _serviceRequests;

    public HomeController(
        IClientService clients,
        IContractService contracts,
        IServiceRequestService serviceRequests)
    {
        _clients = clients;
        _contracts = contracts;
        _serviceRequests = serviceRequests;
    }

    public async Task<IActionResult> Index()
    {
        var allContracts = (await _contracts.GetAllAsync()).ToList();

        ViewBag.ClientCount = (await _clients.GetAllAsync()).Count();
        ViewBag.ContractCount = allContracts.Count;
        ViewBag.ActiveContracts = allContracts.Count(c => c.Status == ContractStatus.Active);
        ViewBag.RequestCount = (await _serviceRequests.GetAllAsync()).Count();

        // Show the 5 most recently started contracts on the dashboard.
        var recent = allContracts.OrderByDescending(c => c.StartDate).Take(5).ToList();
        return View(recent);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
