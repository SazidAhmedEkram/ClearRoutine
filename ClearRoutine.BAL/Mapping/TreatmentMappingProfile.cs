using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.DAL.Entities;

namespace ClearRoutine.BAL.Mapping;

public class TreatmentMappingProfile : Profile
{
    public TreatmentMappingProfile()
    {
        CreateMap<TreatmentRequestDto, Treatment>(MemberList.Source);
        CreateMap<Treatment, TreatmentResponseDto>();
    }
}
