using ClearRoutine.BAL.DTOs;

namespace ClearRoutine.BAL.Interfaces;

public interface IMedicineService
{
    Task<bool> IsDuplicateAsync(
        MedicineRequestDto request, Guid userId, Guid? excludeId = null);

    Task<MedicineResponseDto> CreateAsync(MedicineRequestDto request, Guid userId);

    Task<List<MedicineResponseDto>> GetAllAsync(Guid userId);

    Task<MedicineResponseDto?> GetByIdAsync(Guid id, Guid userId);

    Task<MedicineResponseDto?> UpdateAsync(Guid id, MedicineRequestDto request, Guid userId);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}
