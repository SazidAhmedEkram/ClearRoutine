
using ClearRoutine.DAL.Data;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Repositories;

public class MedicineScheduleRepository : IMedicineScheduleRepository
{
    private readonly AppDbContext _context;

    public MedicineScheduleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MedicineSchedule>> GetAllByUserIdAsync(Guid userId)
    {
        return await _context.MedicineSchedules
            .Include(s => s.Medicine)
            .Include(s => s.ScheduleTimes)
            .Where(s => s.UserId == userId)
            .ToListAsync();
    }

    public async Task<MedicineSchedule?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.MedicineSchedules
            .Include(s => s.Medicine)
            .Include(s => s.ScheduleTimes)
            .FirstOrDefaultAsync(s =>
                s.Id == id && s.UserId == userId);
    }

    public async Task<MedicineSchedule> CreateAsync(MedicineSchedule schedule)
    {
        await _context.MedicineSchedules.AddAsync(schedule);
        await _context.SaveChangesAsync();

        return schedule;
    }

    public async Task<MedicineSchedule?> UpdateAsync(MedicineSchedule schedule)
    {
        var existingSchedule = await _context.MedicineSchedules
            .Include(s => s.ScheduleTimes)
            .FirstOrDefaultAsync(s =>
                s.Id == schedule.Id &&
                s.UserId == schedule.UserId);

        if (existingSchedule == null)
        {
            return null;
        }

        // Update the main schedule
        existingSchedule.StartDate = schedule.StartDate;
        existingSchedule.EndDate = schedule.EndDate;
        existingSchedule.IsActive = schedule.IsActive;

        // Remove old schedule times
        var oldTimes = existingSchedule.ScheduleTimes.ToList();

        _context.ScheduleTimes.RemoveRange(oldTimes);

        await _context.SaveChangesAsync();

        // Add the new schedule times
        foreach (var time in schedule.ScheduleTimes)
        {
            time.Id = Guid.NewGuid();
            time.ScheduleId = existingSchedule.Id;
        }

        await _context.ScheduleTimes.AddRangeAsync(schedule.ScheduleTimes);

        await _context.SaveChangesAsync();

        // Return the updated schedule with its new times
        existingSchedule.ScheduleTimes = schedule.ScheduleTimes;

        return existingSchedule;
    }
    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var schedule = await _context.MedicineSchedules
            .FirstOrDefaultAsync(s =>
                s.Id == id && s.UserId == userId);

        if (schedule == null)
        {
            return false;
        }

        _context.MedicineSchedules.Remove(schedule);

        await _context.SaveChangesAsync();

        return true;
    }
}
