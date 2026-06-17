using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Api.Dtos;
using GLMS.Api.Models;
using GLMS.Api.Models.Enums;
using GLMS.Api.Services.Interfaces;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/contracts")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _service;

    public ContractsController(IContractService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] ContractStatus? status)
    {
        var contracts = await _service.FilterAsync(from, to, status);
        return Ok(contracts);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var contract = await _service.GetByIdAsync(id);
        if (contract == null) return NotFound();
        return Ok(contract);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ContractDto model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var created = await _service.CreateAsync(model, signedAgreement: null);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ContractDto model)
    {
        if (id != model.Id) return BadRequest(new { error = "Route id and payload id must match" });
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var existing = await _service.GetByIdAsync(id);
        if (existing == null) return NotFound();

        try
        {
            var updated = await _service.UpdateAsync(model, signedAgreement: null);
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] StatusChangeRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (!Enum.TryParse<ContractStatus>(req.NewStatus, true, out var status))
        {
            return BadRequest(new { error = "Invalid status. Allowed: Draft, Active, Expired, OnHold." });
        }

        var existing = await _service.GetByIdAsync(id);
        if (existing == null) return NotFound();

        try
        {
            await _service.UpdateStatusAsync(id, status);
            var refreshed = await _service.GetByIdAsync(id);
            return Ok(refreshed);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null) return NotFound();

        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
