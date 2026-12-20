using ClearRoutine.BAL.DTOs;

namespace ClearRoutine.BAL.Interfaces;

public interface ITreatmentService
{
    Task<bool> IsDuplicateAsync(
        TreatmentRequestDto request, Guid userId, Guid? excludeId = null);

    Task<TreatmentResponseDto> CreateAsync(
        TreatmentRequestDto request, Guid userId);

    Task<List<TreatmentResponseDto>> GetAllAsync(Guid userId);

    Task<TreatmentResponseDto?> GetByIdAsync(Guid id, Guid userId);

    Task<TreatmentResponseDto?> UpdateAsync(
        Guid id, TreatmentRequestDto request, Guid userId);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}
