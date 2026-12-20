using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.DAL.Entities;

namespace ClearRoutine.BAL.Mapping;

public class MedicineMappingProfile : Profile
{
    public MedicineMappingProfile()
    {
        CreateMap<MedicineRequestDto, Medicine>(MemberList.Source);
        CreateMap<Medicine, MedicineResponseDto>();
    }
}
