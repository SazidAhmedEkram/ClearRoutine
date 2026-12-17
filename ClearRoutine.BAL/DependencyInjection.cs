using Microsoft.Extensions.DependencyInjection;

namespace ClearRoutine.BAL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(
        this IServiceCollection services)
    {
        // Register business logic services here later.

        return services;
    }
}