using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Api.Dtos;
using GLMS.Api.Services.Interfaces;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/servicerequests")]
public class ServiceRequestsController : ControllerBase
{
    private readonly IServiceRequestService _service;

    public ServiceRequestsController(IServiceRequestService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? contractId)
    {
        var data = contractId.HasValue
            ? await _service.GetByContractAsync(contractId.Value)
            : await _service.GetAllAsync();
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sr = await _service.GetByIdAsync(id);
        if (sr == null) return NotFound();
        return Ok(sr);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ServiceRequestDto model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var created = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
