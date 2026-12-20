using ClearRoutine.DAL.Entities;

namespace ClearRoutine.DAL.Interfaces;

public interface ITreatmentRepository
{
    Task<Treatment> AddAsync(Treatment treatment);

    Task<Treatment> UpdateAsync(Treatment treatment);

    Task DeleteAsync(Treatment treatment);

    Task<List<Treatment>> GetAllByUserIdAsync(Guid userId);

    Task<Treatment?> GetByIdAsync(Guid id, Guid userId);

    Task<bool> ExistsAsync(Guid userId, string name, Guid? excludeId = null);
}
