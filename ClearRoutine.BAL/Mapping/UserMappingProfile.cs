using AutoMapper;
using ClearRoutine.BAL.DTOs;
using ClearRoutine.DAL.Entities;

namespace ClearRoutine.BAL.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<RegisterRequestDto, ApplicationUser>();
        CreateMap<ApplicationUser, RegisterResponseDto>();
        CreateMap<LoginRequestDto, JwtSettings>();
    }
}