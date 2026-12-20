
using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;

namespace ClearRoutine.BAL.Services;

public class MedicineScheduleService : IMedicineScheduleService
{
    private readonly IMedicineScheduleRepository _scheduleRepository;
    private readonly IMedicineRepository _medicineRepository;
    private readonly IMapper _mapper;

    public MedicineScheduleService(
        IMedicineScheduleRepository scheduleRepository,
        IMedicineRepository medicineRepository,
        IMapper mapper)
    {
        _scheduleRepository = scheduleRepository;
        _medicineRepository = medicineRepository;
        _mapper = mapper;
    }

    public async Task<List<MedicineScheduleResponseDto>> GetAllAsync(
        Guid userId)
    {
        var schedules =
            await _scheduleRepository.GetAllByUserIdAsync(userId);

        return _mapper.Map<List<MedicineScheduleResponseDto>>(schedules);
    }

    public async Task<MedicineScheduleResponseDto?> GetByIdAsync(
        Guid id, Guid userId)
    {
        var schedule =
            await _scheduleRepository.GetByIdAsync(id, userId);

        if (schedule == null)
        {
            return null;
        }

        return _mapper.Map<MedicineScheduleResponseDto>(schedule);
    }

    public async Task<MedicineScheduleResponseDto> CreateAsync(
        CreateMedicineScheduleRequestDto request, Guid userId)
    {
        // Check medicine ownership
        var medicine = await _medicineRepository.GetByIdAsync(
            request.MedicineId, userId);

        if (medicine == null)
        {
            throw new ArgumentException(
                "Medicine not found or you do not have permission to use it.");
        }

        // Validate dates
        if (request.EndDate.HasValue &&
            request.EndDate.Value.Date < request.StartDate.Date)
        {
            throw new ArgumentException(
                "End date cannot be earlier than start date.");
        }

        // Validate dose times
        if (request.ScheduleTimes == null ||
            request.ScheduleTimes.Count == 0)
        {
            throw new ArgumentException(
                "At least one schedule time is required.");
        }

        // Map DTO to entity
        var schedule = _mapper.Map<MedicineSchedule>(request);

        schedule.Id = Guid.NewGuid();
        schedule.UserId = userId;
        schedule.CreatedAt = DateTime.UtcNow;
        schedule.IsActive = true;

        foreach (var time in schedule.ScheduleTimes)
        {
            time.Id = Guid.NewGuid();
        }

        var createdSchedule =
            await _scheduleRepository.CreateAsync(schedule);

        return _mapper.Map<MedicineScheduleResponseDto>(createdSchedule);
    }

    public async Task<MedicineScheduleResponseDto?> UpdateAsync(
        Guid id,
        UpdateMedicineScheduleRequestDto request,
        Guid userId)
    {
        if (request.EndDate.HasValue &&
            request.EndDate.Value.Date < request.StartDate.Date)
        {
            throw new ArgumentException(
                "End date cannot be earlier than start date.");
        }

        if (request.ScheduleTimes == null ||
            request.ScheduleTimes.Count == 0)
        {
            throw new ArgumentException(
                "At least one schedule time is required.");
        }

        var schedule = new MedicineSchedule
        {
            Id = id,
            UserId = userId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = request.IsActive,

            ScheduleTimes = _mapper.Map<List<ScheduleTime>>(
                request.ScheduleTimes)
        };

        foreach (var time in schedule.ScheduleTimes)
        {
            time.Id = Guid.NewGuid();
        }

        var updatedSchedule =
            await _scheduleRepository.UpdateAsync(schedule);

        if (updatedSchedule == null)
        {
            return null;
        }

        return _mapper.Map<MedicineScheduleResponseDto>(updatedSchedule);
    }
    
    
    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        return await _scheduleRepository.DeleteAsync(id, userId);
    }
}
