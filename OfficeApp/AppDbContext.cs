using Microsoft.EntityFrameworkCore;

namespace OfficeApp;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Department> Departments { get; set; }
}


