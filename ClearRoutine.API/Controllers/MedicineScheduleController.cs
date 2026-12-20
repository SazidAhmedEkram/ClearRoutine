
using System.Security.Claims;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClearRoutine.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class MedicineScheduleController : ControllerBase
{
    private readonly IMedicineScheduleService _scheduleService;

    public MedicineScheduleController(
        IMedicineScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    private Guid GetUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    // POST: /MedicineSchedule
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMedicineScheduleRequestDto request)
    {
        try
        {
            var userId = GetUserId();

            var result = await _scheduleService.CreateAsync(
                request, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: /MedicineSchedule
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var result = await _scheduleService.GetAllAsync(userId);

        return Ok(result);
    }

    // GET: /MedicineSchedule/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();

        var result = await _scheduleService.GetByIdAsync(
            id, userId);

        if (result == null)
        {
            return NotFound("Medicine schedule not found.");
        }

        return Ok(result);
    }

    // PUT: /MedicineSchedule/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateMedicineScheduleRequestDto request)
    {
        try
        {
            var userId = GetUserId();

            var result = await _scheduleService.UpdateAsync(
                id, request, userId);

            if (result == null)
            {
                return NotFound("Medicine schedule not found.");
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: /MedicineSchedule/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();

        var result = await _scheduleService.DeleteAsync(
            id, userId);

        if (!result)
        {
            return NotFound("Medicine schedule not found.");
        }

        return Ok("Medicine schedule deleted successfully.");
    }
}
