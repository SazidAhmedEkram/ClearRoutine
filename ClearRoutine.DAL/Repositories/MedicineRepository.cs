
using ClearRoutine.DAL.Data;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Repositories;

public class MedicineRepository : IMedicineRepository
{
    private readonly AppDbContext _context;

    public MedicineRepository(AppDbContext context)
    {
        _context = context;
    }

    // Create medicine
    public async Task<Medicine> CreateAsync(Medicine medicine)
    {
        await _context.Medicines.AddAsync(medicine);

        await _context.SaveChangesAsync();

        return medicine;
    }

    // Get all medicines of a user
    public async Task<List<Medicine>> GetAllAsync(Guid userId)
    {
        return await _context.Medicines
            .Where(m => m.UserId == userId)
            .ToListAsync();
    }

    // Get a specific medicine of a user
    public async Task<Medicine?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.Medicines
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
    }

    public async Task<bool> ExistsAsync(
        Guid userId, string name, string type, string strength, Guid? excludeId = null)
    {
        return await _context.Medicines.AnyAsync(m =>
            m.UserId == userId &&
            (excludeId == null || m.Id != excludeId) &&
            m.MedicineName.Trim() == name &&
            m.MedicineType.Trim() == type &&
            m.Strength.Trim() == strength);
    }

    // Update medicine
    public async Task<Medicine?> UpdateAsync(Medicine medicine)
    {
        var existingMedicine = await _context.Medicines
            .FirstOrDefaultAsync(m =>
                m.Id == medicine.Id && m.UserId == medicine.UserId);

        if (existingMedicine == null)
        {
            return null;
        }

        existingMedicine.MedicineName = medicine.MedicineName;
        existingMedicine.MedicineType = medicine.MedicineType;
        existingMedicine.Strength = medicine.Strength;
        existingMedicine.Description = medicine.Description;
        existingMedicine.Instructions = medicine.Instructions;

        await _context.SaveChangesAsync();

        return existingMedicine;
    }

    // Delete medicine
    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var medicine = await _context.Medicines
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (medicine == null)
        {
            return false;
        }

        _context.Medicines.Remove(medicine);

        await _context.SaveChangesAsync();

        return true;
    }

}

