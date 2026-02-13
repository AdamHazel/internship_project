using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace cy_api.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task MigrateAsync(IServiceProvider services, bool inDevelopment = false, bool reset = false)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        if (inDevelopment && reset)
            await db.Database.EnsureDeletedAsync();
        
        await db.Database.MigrateAsync();
    }
}