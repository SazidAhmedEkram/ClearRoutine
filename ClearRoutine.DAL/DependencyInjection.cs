using ClearRoutine.DAL.Data;
using ClearRoutine.DAL.Interfaces;
using ClearRoutine.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClearRoutine.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        string connectionString
    )
    {
        var serverVersion = ServerVersion.AutoDetect(connectionString);

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, serverVersion));
        
        
        // Register 
        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddScoped<IMedicineRepository, MedicineRepository>();

        services.AddScoped<ITreatmentRepository, TreatmentRepository>();
        
        services.AddScoped<IMedicineScheduleRepository, MedicineScheduleRepository>();

 
        
        return services;
    }
}
