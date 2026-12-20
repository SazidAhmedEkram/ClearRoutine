
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClearRoutine.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class MedicineController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicineController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    // Get logged-in user's ID
    private Guid GetUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    // Create medicine
    [HttpPost]
    public async Task<IActionResult> CreateMedicine(
        MedicineRequestDto request)
    {
        Guid userId = GetUserId();

        if (await _medicineService.IsDuplicateAsync(request, userId))
        {
            return Conflict("This medicine already exists.");
        }

        var response = await _medicineService.CreateAsync(
            request, userId);

        return CreatedAtAction(nameof(GetMedicineById), new { id = response.Id }, response);
    }

    // Get all medicines
    [HttpGet]
    public async Task<IActionResult> GetAllMedicines()
    {
        Guid userId = GetUserId();

        var response = await _medicineService.GetAllAsync(userId);

        return Ok(response);
    }

    // Get medicine by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMedicineById(Guid id)
    {
        Guid userId = GetUserId();

        var response = await _medicineService.GetByIdAsync(
            id, userId);

        if (response == null)
        {
            return NotFound("Medicine not found.");
        }

        return Ok(response);
    }

    // Update medicine
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMedicine(
        Guid id, MedicineRequestDto request)
    {
        Guid userId = GetUserId();

        var existingMedicine = await _medicineService.GetByIdAsync(id, userId);

        if (existingMedicine == null)
        {
            return NotFound("Medicine not found.");
        }

        if (await _medicineService.IsDuplicateAsync(request, userId, id))
        {
            return Conflict("This medicine already exists.");
        }

        var response = await _medicineService.UpdateAsync(
            id, request, userId);

        if (response == null)
        {
            return NotFound("Medicine not found.");
        }

        return Ok(response);
    }

    // Delete medicine
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMedicine(Guid id)
    {
        Guid userId = GetUserId();

        var response = await _medicineService.DeleteAsync(
            id, userId);

        if (!response)
        {
            return NotFound("Medicine not found.");
        }

        return Ok("Medicine deleted successfully.");
    }
}
