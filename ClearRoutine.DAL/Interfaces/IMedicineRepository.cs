using ClearRoutine.DAL.Entities;

namespace ClearRoutine.DAL.Interfaces;

public interface IMedicineRepository
{
    Task<Medicine> CreateAsync(Medicine medicine);

    Task<List<Medicine>> GetAllAsync(Guid userId);

    Task<Medicine?> GetByIdAsync(Guid id, Guid userId);

    Task<Medicine?> UpdateAsync(Medicine medicine);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}