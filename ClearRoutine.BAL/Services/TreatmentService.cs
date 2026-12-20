
using System.ComponentModel.DataAnnotations;
using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;

namespace ClearRoutine.BAL.Services;

public class TreatmentService : ITreatmentService
{
    private readonly ITreatmentRepository _treatmentRepository;
    private readonly IMapper _mapper;

    public TreatmentService(
        ITreatmentRepository treatmentRepository,
        IMapper mapper)
    {
        _treatmentRepository = treatmentRepository;
        _mapper = mapper;
    }

    public async Task<bool> IsDuplicateAsync(
        TreatmentRequestDto request, Guid userId, Guid? excludeId = null)
    {
        return await _treatmentRepository.ExistsAsync(
            userId, request.Name.Trim(), excludeId);
    }

    // Create treatment
    public async Task<TreatmentResponseDto> CreateAsync(
        TreatmentRequestDto request, Guid userId)
    {
        ValidateRequest(request);

        var treatment = _mapper.Map<Treatment>(request);
        treatment.Name = treatment.Name.Trim();

        treatment.Id = Guid.NewGuid();
        treatment.UserId = userId;

        var createdTreatment =
            await _treatmentRepository.AddAsync(treatment);

        return _mapper.Map<TreatmentResponseDto>(createdTreatment);
    }

    // Get all treatments of a user
    public async Task<List<TreatmentResponseDto>> GetAllAsync(Guid userId)
    {
        var treatments =
            await _treatmentRepository.GetAllByUserIdAsync(userId);

        return _mapper.Map<List<TreatmentResponseDto>>(treatments);
    }

    // Get treatment by ID
    public async Task<TreatmentResponseDto?> GetByIdAsync(
        Guid id, Guid userId)
    {
        var treatment =
            await _treatmentRepository.GetByIdAsync(id, userId);

        if (treatment == null)
        {
            return null;
        }

        return _mapper.Map<TreatmentResponseDto>(treatment);
    }

    // Update treatment
    public async Task<TreatmentResponseDto?> UpdateAsync(
        Guid id, TreatmentRequestDto request, Guid userId)
    {
        ValidateRequest(request);

        var treatment =
            await _treatmentRepository.GetByIdAsync(id, userId);

        if (treatment == null)
        {
            return null;
        }

        _mapper.Map(request, treatment);
        treatment.Name = treatment.Name.Trim();

        var updatedTreatment =
            await _treatmentRepository.UpdateAsync(treatment);

        return _mapper.Map<TreatmentResponseDto>(updatedTreatment);
    }

    // Delete treatment
    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var treatment =
            await _treatmentRepository.GetByIdAsync(id, userId);

        if (treatment == null)
        {
            return false;
        }

        await _treatmentRepository.DeleteAsync(treatment);

        return true;
    }

    // Validate request DTO
    private static void ValidateRequest(TreatmentRequestDto request)
    {
        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            true);
    }
}
