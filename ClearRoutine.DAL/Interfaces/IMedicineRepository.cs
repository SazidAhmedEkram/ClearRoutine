using ClearRoutine.DAL.Entities;

namespace ClearRoutine.DAL.Interfaces;

public interface IMedicineRepository
{
    Task<Medicine> CreateAsync(Medicine medicine);

    Task<List<Medicine>> GetAllAsync(Guid userId);

    Task<Medicine?> GetByIdAsync(Guid id, Guid userId);

    Task<bool> ExistsAsync(
        Guid userId, string name, string type, string strength, Guid? excludeId = null);

    Task<Medicine?> UpdateAsync(Medicine medicine);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}
