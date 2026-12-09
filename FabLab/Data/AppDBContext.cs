using Microsoft.EntityFrameworkCore;
using Api.Models;
namespace Api.Data;

public class AppDBContext : DbContext
{
    public DbSet<User> Users { get; set; } 
    public DbSet<Device> Devices { get; set; } 
    public DbSet<UserPermission> UserPermissions { get; set; } 
    public AppDBContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions)
    {

    }
}
