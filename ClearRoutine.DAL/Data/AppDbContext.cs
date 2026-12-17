using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Data;

public class AppDbContext :DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}