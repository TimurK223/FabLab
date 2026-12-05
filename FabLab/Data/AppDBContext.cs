using Microsoft.EntityFrameworkCore;
using Api.Models;
namespace Api.Data;

public class AppDBContext : DbContext
{
    public DbSet<User> User { get; set; } 
    public DbSet<Device> Device { get; set; } 
    public DbSet<UserPermission> UserPermission { get; set; } 
    public AppDBContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions)
    {

    }
}
