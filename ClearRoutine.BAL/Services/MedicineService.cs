using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;

namespace ClearRoutine.BAL.Services;

public class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _medicineRepository;
    private readonly IMapper _mapper;

    public MedicineService(
        IMedicineRepository medicineRepository,
        IMapper mapper)
    {
        _medicineRepository = medicineRepository;
        _mapper = mapper;
    }

    public async Task<bool> IsDuplicateAsync(
        MedicineRequestDto request, Guid userId, Guid? excludeId = null)
    {
        return await _medicineRepository.ExistsAsync(
            userId, request.MedicineName.Trim(), request.MedicineType.Trim(),
            request.Strength.Trim(), excludeId);
    }

    // Create medicine
    public async Task<MedicineResponseDto> CreateAsync(
        MedicineRequestDto request,
        Guid userId)
    {
        var medicine = _mapper.Map<Medicine>(request);
        Normalize(medicine);

        // Assign medicine ownership from authenticated user.
        medicine.UserId = userId;

        var createdMedicine = await _medicineRepository.CreateAsync(medicine);

        return _mapper.Map<MedicineResponseDto>(createdMedicine);
    }

    // Get all medicines
    public async Task<List<MedicineResponseDto>> GetAllAsync(Guid userId)
    {
        var medicines = await _medicineRepository.GetAllAsync(userId);

        return _mapper.Map<List<MedicineResponseDto>>(medicines);
    }

    // Get medicine by ID
    public async Task<MedicineResponseDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var medicine = await _medicineRepository.GetByIdAsync(id, userId);

        if (medicine == null)
        {
            return null;
        }

        return _mapper.Map<MedicineResponseDto>(medicine);
    }

    // Update medicine
    public async Task<MedicineResponseDto?> UpdateAsync(
        Guid id,
        MedicineRequestDto request,
        Guid userId)
    {
        var existingMedicine = await _medicineRepository.GetByIdAsync(id, userId);

        if (existingMedicine == null)
        {
            return null;
        }

        _mapper.Map(request, existingMedicine);
        Normalize(existingMedicine);

        var updatedMedicine = await _medicineRepository.UpdateAsync(existingMedicine);

        if (updatedMedicine == null)
        {
            return null;
        }

        return _mapper.Map<MedicineResponseDto>(updatedMedicine);
    }

    // Delete medicine
    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        return await _medicineRepository.DeleteAsync(id, userId);
    }

    private static void Normalize(Medicine medicine)
    {
        medicine.MedicineName = medicine.MedicineName.Trim();
        medicine.MedicineType = medicine.MedicineType.Trim();
        medicine.Strength = medicine.Strength.Trim();
    }
}
