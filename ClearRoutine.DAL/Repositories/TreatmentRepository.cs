using ClearRoutine.DAL.Data;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Repositories;

public class TreatmentRepository : ITreatmentRepository
{
    private readonly AppDbContext _context;

    public TreatmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Treatment> AddAsync(Treatment treatment)
    {
        await _context.Treatments.AddAsync(treatment);
        await _context.SaveChangesAsync();

        return treatment;
    }

    public async Task<Treatment> UpdateAsync(Treatment treatment)
    {
        await _context.SaveChangesAsync();

        return treatment;
    }

    public async Task DeleteAsync(Treatment treatment)
    {
        _context.Treatments.Remove(treatment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Treatment>> GetAllByUserIdAsync(Guid userId)
    {
        return await _context.Treatments
            .Where(t => t.UserId == userId)
            .ToListAsync();
    }

    public async Task<Treatment?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.Treatments
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<bool> ExistsAsync(Guid userId, string name, Guid? excludeId = null)
    {
        return await _context.Treatments.AnyAsync(t =>
            t.UserId == userId &&
            (excludeId == null || t.Id != excludeId) &&
            t.Name.Trim() == name);
    }

}
