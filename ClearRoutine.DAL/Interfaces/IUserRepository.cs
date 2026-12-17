using ClearRoutine.DAL.Entities;

namespace ClearRoutine.DAL.Interfaces;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByEmailAsync(string email);

    Task AddAsync(ApplicationUser user);
}