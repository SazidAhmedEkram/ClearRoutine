using ClearRoutine.DAL.Entities;

namespace ClearRoutine.DAL.Interfaces;

public interface IMedicineScheduleRepository
{
    Task<List<MedicineSchedule>> GetAllByUserIdAsync(Guid userId);

    Task<MedicineSchedule?> GetByIdAsync(Guid id, Guid userId);

    Task<MedicineSchedule> CreateAsync(MedicineSchedule schedule);

    Task<MedicineSchedule?> UpdateAsync(MedicineSchedule schedule);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}