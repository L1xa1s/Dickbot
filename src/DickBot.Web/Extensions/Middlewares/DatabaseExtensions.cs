using DickBot.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DickBot.Web;

public static class DatabaseExtensions
{
    public static async Task MigrateDatabaseAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<UserDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
