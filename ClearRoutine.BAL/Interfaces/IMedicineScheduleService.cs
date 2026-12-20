using ClearRoutine.BAL.DTOs;

namespace ClearRoutine.BAL.Interfaces;

public interface IMedicineScheduleService
{
    Task<List<MedicineScheduleResponseDto>> GetAllAsync(Guid userId);

    Task<MedicineScheduleResponseDto?> GetByIdAsync(
        Guid id, Guid userId);

    Task<MedicineScheduleResponseDto> CreateAsync(
        CreateMedicineScheduleRequestDto request, Guid userId);

    Task<MedicineScheduleResponseDto?> UpdateAsync(
        Guid id, UpdateMedicineScheduleRequestDto request, Guid userId);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}