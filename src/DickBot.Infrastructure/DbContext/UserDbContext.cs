using DickBot.Core;
using Microsoft.EntityFrameworkCore;
namespace DickBot.Infrastructure;

public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options) 
{
    public DbSet<UserEntity> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserDbContext).Assembly);
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}