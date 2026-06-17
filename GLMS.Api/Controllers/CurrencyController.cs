using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Api.Services.Interfaces;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/currency")]
public class CurrencyController : ControllerBase
{
    private readonly ICurrencyService _service;

    public CurrencyController(ICurrencyService service) => _service = service;

    [HttpGet("usd-to-zar")]
    public async Task<IActionResult> ConvertUsdToZar([FromQuery] decimal amount)
    {
        if (amount < 0) return BadRequest(new { error = "Amount cannot be negative" });
        var result = await _service.ConvertUsdToZarAsync(amount);
        return Ok(result);
    }
}
