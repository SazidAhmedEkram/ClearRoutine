using ClearRoutine.DAL.Data;
using ClearRoutine.DAL.Entities;
using ClearRoutine.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email
        );
    }

    public async Task AddAsync(ApplicationUser user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}