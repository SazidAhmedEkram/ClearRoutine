using ClearRoutine.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClearRoutine.DAL.Data;

public class AppDbContext :DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ApplicationUser> Users { get; set; }

    public DbSet<Medicine> Medicines { get; set; }

    public DbSet<Treatment> Treatments { get; set; }
}
