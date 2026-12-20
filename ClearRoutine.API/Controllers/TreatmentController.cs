
using System.Security.Claims;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClearRoutine.API.Controllers;

[Route("[controller]")]
[ApiController]
[Authorize]
public class TreatmentController : ControllerBase
{
    private readonly ITreatmentService _treatmentService;

    public TreatmentController(ITreatmentService treatmentService)
    {
        _treatmentService = treatmentService;
    }

    // Get logged-in user's ID from JWT
    private Guid GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var id))
        {
            throw new UnauthorizedAccessException("Invalid user identity.");
        }

        return id;
    }

    // Create treatment
    [HttpPost]
    public async Task<IActionResult> Create(TreatmentRequestDto request)
    {
        var userId = GetUserId();

        if (await _treatmentService.IsDuplicateAsync(request, userId))
        {
            return Conflict("This treatment already exists.");
        }

        var treatment = await _treatmentService.CreateAsync(request, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = treatment.Id },
            treatment);
    }

    // Get all treatments
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var treatments = await _treatmentService.GetAllAsync(userId);

        return Ok(treatments);
    }

    // Get treatment by ID
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();

        var treatment = await _treatmentService.GetByIdAsync(id, userId);

        if (treatment == null)
        {
            return NotFound(new
            {
                message = "Treatment not found."
            });
        }

        return Ok(treatment);
    }

    // Update treatment
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        TreatmentRequestDto request)
    {
        var userId = GetUserId();

        var existingTreatment = await _treatmentService.GetByIdAsync(id, userId);

        if (existingTreatment == null)
        {
            return NotFound(new { message = "Treatment not found." });
        }

        if (await _treatmentService.IsDuplicateAsync(request, userId, id))
        {
            return Conflict("This treatment already exists.");
        }

        var treatment = await _treatmentService.UpdateAsync(
            id,
            request,
            userId);

        if (treatment == null)
        {
            return NotFound(new
            {
                message = "Treatment not found."
            });
        }

        return Ok(treatment);
    }

    // Delete treatment
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();

        var deleted = await _treatmentService.DeleteAsync(id, userId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Treatment not found."
            });
        }

        return NoContent();
    }
}
