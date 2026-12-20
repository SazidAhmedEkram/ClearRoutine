using ClearRoutine.BAL.Interfaces;
using ClearRoutine.BAL.Mapping;
using ClearRoutine.BAL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClearRoutine.BAL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(
        this IServiceCollection services)
    {
         // Register AutoMapper.
        services.AddAutoMapper(cfg => { }, typeof(UserMappingProfile));

        // Register business services.
        services.AddScoped<IAuthService, AuthService>();
        
        // JWT
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        
        services.AddScoped<IMedicineService, MedicineService>();

        services.AddScoped<ITreatmentService, TreatmentService>();
        
        services.AddScoped<IMedicineScheduleService, MedicineScheduleService>();

        return services;
    }
}
