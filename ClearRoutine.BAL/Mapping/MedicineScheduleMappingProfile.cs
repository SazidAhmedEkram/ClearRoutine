using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.DAL.Entities;

namespace ClearRoutine.BAL.Mapping;

public class MedicineScheduleMappingProfile : Profile
{
    public MedicineScheduleMappingProfile()
    {
        CreateMap<ScheduleTimeRequestDto, ScheduleTime>();

        CreateMap<ScheduleTime, ScheduleTimeRequestDto>();

        CreateMap<CreateMedicineScheduleRequestDto, MedicineSchedule>();

        CreateMap<UpdateMedicineScheduleRequestDto, MedicineSchedule>();

        CreateMap<MedicineSchedule, MedicineScheduleResponseDto>();
    }
}